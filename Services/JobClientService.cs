using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Panwar.Api.Services;

public class JobClientService : IJobClientService
{
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromHours(6);
    private const int MaxGraphCalls = 8;
    private static readonly Regex JobFolder = new("^([A-Za-z]{2,5})([0-9]{4,5})(?![A-Za-z0-9])", RegexOptions.Compiled);
    private static readonly Folders Empty = new(new Dictionary<string, string>(), new Dictionary<string, IReadOnlyList<string>>());

    private readonly IGraphService _graphService;
    private readonly ILogger<JobClientService> _logger;
    private readonly string _siteId;
    private readonly string[] _jobsPaths;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);
    private readonly SemaphoreSlim _graphCalls = new(MaxGraphCalls, MaxGraphCalls);

    private Folders? _cache;
    private DateTime _cachedAt;

    public JobClientService(IGraphService graphService, IConfiguration configuration, ILogger<JobClientService> logger)
    {
        _graphService = graphService;
        _logger = logger;
        _siteId = configuration["SHAREPOINT_SITE_ID"]
            ?? throw new InvalidOperationException("SHAREPOINT_SITE_ID not configured");
        _jobsPaths = JobsPaths.From(configuration);
    }

    public async Task<IReadOnlyDictionary<string, string>> GetClientsByPrefixAsync(CancellationToken cancellationToken = default)
        => (await GetAsync(cancellationToken)).Names;

    public async Task<IReadOnlyDictionary<string, IReadOnlyList<string>>> GetJobFoldersByPrefixAsync(CancellationToken cancellationToken = default)
        => (await GetAsync(cancellationToken)).JobFolders;

    private async Task<Folders> GetAsync(CancellationToken cancellationToken)
    {
        if (IsFresh()) return _cache!;

        await _refreshLock.WaitAsync(cancellationToken);
        try
        {
            if (IsFresh()) return _cache!;

            _cache = await LoadAsync(cancellationToken);
            _cachedAt = DateTime.UtcNow;
            return _cache;
        }
        catch (Exception ex) when (ex is GraphApiException or HttpRequestException)
        {
            _logger.LogError(ex, "Could not read job folders from SharePoint");
            return _cache ?? Empty;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    public void Invalidate() => _cachedAt = DateTime.MinValue;

    private bool IsFresh() => _cache is not null && DateTime.UtcNow - _cachedAt < CacheLifetime;

    private async Task<Folders> LoadAsync(CancellationToken cancellationToken)
    {
        var clients = (await Task.WhenAll(_jobsPaths.Select(async root =>
                (await FoldersInAsync(root, cancellationToken)).Select(name => (Client: name, Path: $"{root}/{name}")))))
            .SelectMany(c => c).ToList();
        var inClients = await Task.WhenAll(clients.Select(async c => (c.Client, c.Path, Folders: await FoldersInAsync(c.Path, cancellationToken))));
        var nested = inClients.SelectMany(c => c.Folders.Where(f => !JobFolder.IsMatch(f)).Select(f => (c.Client, Path: $"{c.Path}/{f}"))).ToList();
        var inNested = await Task.WhenAll(nested.Select(async n => (n.Client, n.Path, Folders: await FoldersInAsync(n.Path, cancellationToken))));

        var found = inClients.Concat(inNested)
            .SelectMany(c => c.Folders.Select(f => JobFolder.Match(f)).Where(m => m.Success)
                .Select(m => (Prefix: m.Groups[1].Value.ToUpperInvariant(), Number: long.Parse(m.Groups[2].Value), c.Client, c.Path)))
            .GroupBy(j => j.Prefix)
            .ToDictionary(
                g => g.Key,
                g => g.GroupBy(j => (j.Client, j.Path)).OrderByDescending(p => p.Max(j => j.Number)).Select(p => p.Key).ToList(),
                StringComparer.OrdinalIgnoreCase);

        _logger.LogInformation("Loaded {Count} job prefixes from SharePoint", found.Count);
        return new Folders(
            found.ToDictionary(p => p.Key, p => p.Value[0].Client, StringComparer.OrdinalIgnoreCase),
            found.ToDictionary(p => p.Key, p => (IReadOnlyList<string>)p.Value.Select(v => v.Path).ToList(), StringComparer.OrdinalIgnoreCase));
    }

    private async Task<List<string>> FoldersInAsync(string path, CancellationToken cancellationToken)
    {
        await _graphCalls.WaitAsync(cancellationToken);
        try
        {
            return (await _graphService.GetChildrenAsync(_siteId, path, cancellationToken)).Where(i => i.IsFolder).Select(i => i.Name).ToList();
        }
        finally
        {
            _graphCalls.Release();
        }
    }

    private sealed record Folders(IReadOnlyDictionary<string, string> Names, IReadOnlyDictionary<string, IReadOnlyList<string>> JobFolders);
}
