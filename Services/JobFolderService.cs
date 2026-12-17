using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Panwar.Api.Shared.Extensions;

namespace Panwar.Api.Services;

public sealed record JobFolder(string Path, string WebUrl);

public interface IJobFolderService
{
    Task<JobFolder?> FindAsync(string code, CancellationToken cancellationToken = default);
    Task<JobFolder> CreateAsync(string code, string title, string? clientName, CancellationToken cancellationToken = default);
}

public class JobFolderService : IJobFolderService
{
    private static readonly string[] Subfolders = ["1. Brief", "2. Copy", "3. References", "4. Layout"];
    private static readonly Regex Invalid = new("[\"*:<>?/\\\\|]", RegexOptions.Compiled);
    private static readonly Regex Spaces = new(@"\s+", RegexOptions.Compiled);
    private const int MaxName = 120;

    private readonly IGraphService _graph;
    private readonly IJobClientService _clients;
    private readonly string _siteId;
    private readonly string[] _jobsPaths;

    public JobFolderService(IGraphService graph, IJobClientService clients, IConfiguration configuration)
    {
        _graph = graph;
        _clients = clients;
        _siteId = configuration["SHAREPOINT_SITE_ID"] ?? throw new InvalidOperationException("SHAREPOINT_SITE_ID not configured");
        _jobsPaths = JobsPaths.From(configuration);
    }

    public async Task<JobFolder?> FindAsync(string code, CancellationToken cancellationToken = default)
    {
        if (!(await _clients.GetJobFoldersByPrefixAsync(cancellationToken)).TryGetValue(Prefix(code), out var parents)) return null;
        foreach (var parent in parents)
        {
            if (await FindInAsync(parent, code, cancellationToken) is { } folder) return folder;
        }
        return null;
    }

    public async Task<JobFolder> CreateAsync(string code, string title, string? clientName, CancellationToken cancellationToken = default)
    {
        var existing = await FindAsync(code, cancellationToken);
        if (existing is not null) return existing;
        var clientPath = await ParentPathAsync(code, clientName, cancellationToken);
        existing = await FindInAsync(clientPath, code, cancellationToken);
        if (existing is not null) return existing;

        try
        {
            var folder = await _graph.CreateFolderAsync(_siteId, clientPath, Clean($"{code} - {title}"), cancellationToken);
            var path = $"{clientPath}/{folder.Name}";
            foreach (var sub in Subfolders) await _graph.CreateFolderAsync(_siteId, path, sub, cancellationToken);
            _clients.Invalidate();
            return new JobFolder(path, folder.WebUrl);
        }
        catch (GraphApiException ex)
        {
            throw new RequestValidationException($"SharePoint did not create the folder: {ex.Message}");
        }
    }

    private async Task<string> ParentPathAsync(string code, string? clientName, CancellationToken cancellationToken)
    {
        if ((await _clients.GetJobFoldersByPrefixAsync(cancellationToken)).TryGetValue(Prefix(code), out var known)) return known[0];

        var name = Clean(clientName ?? "");
        foreach (var root in name.Length == 0 ? [] : _jobsPaths)
        {
            var match = (await _graph.GetChildrenAsync(_siteId, root, cancellationToken))
                .FirstOrDefault(i => i.IsFolder && string.Equals(i.Name, name, StringComparison.OrdinalIgnoreCase));
            if (match is not null) return $"{root}/{match.Name}";
        }
        throw new RequestValidationException(
                $"No client folder in SharePoint holds {Prefix(code)} jobs yet. Create the client folder in SharePoint first.");
    }

    private async Task<JobFolder?> FindInAsync(string clientPath, string code, CancellationToken cancellationToken)
    {
        var folder = (await _graph.GetChildrenAsync(_siteId, clientPath, cancellationToken))
            .FirstOrDefault(i => i.IsFolder && StartsWithCode(i.Name, code));
        return folder is null ? null : new JobFolder($"{clientPath}/{folder.Name}", folder.WebUrl);
    }

    private static string Prefix(string code) => new string(code.TakeWhile(char.IsLetter).ToArray()).ToUpperInvariant();

    private static bool StartsWithCode(string name, string code)
        => name.StartsWith(code, StringComparison.OrdinalIgnoreCase) && (name.Length == code.Length || !char.IsLetterOrDigit(name[code.Length]));

    private static string Clean(string name)
    {
        var clean = Spaces.Replace(Invalid.Replace(name, " "), " ").Trim();
        if (clean.Length > MaxName) clean = clean[..MaxName];
        return clean.TrimEnd('.', ' ');
    }
}
