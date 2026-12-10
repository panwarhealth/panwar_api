using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Panwar.Api.Data;
using Panwar.Api.Models.DTOs;

namespace Panwar.Api.Services.JobBoard;

public interface IJbSharePointService
{
    Task<JbFolderDto?> FolderAsync(JbViewer viewer, Guid cardId, string? path, CancellationToken cancellationToken = default);
}

public class JbSharePointService : IJbSharePointService
{
    private readonly AppDbContext _context;
    private readonly IJbCardFinder _cards;
    private readonly IJobClientService _clients;
    private readonly IGraphService _graph;
    private readonly string _siteId;
    private readonly string _jobsPath;

    public JbSharePointService(AppDbContext context, IJbCardFinder cards, IJobClientService clients, IGraphService graph, IConfiguration configuration)
    {
        _context = context;
        _cards = cards;
        _clients = clients;
        _graph = graph;
        _siteId = configuration["SHAREPOINT_SITE_ID"] ?? throw new InvalidOperationException("SHAREPOINT_SITE_ID not configured");
        _jobsPath = configuration["SHAREPOINT_JOBS_PATH"] ?? throw new InvalidOperationException("SHAREPOINT_JOBS_PATH not configured");
    }

    public async Task<JbFolderDto?> FolderAsync(JbViewer viewer, Guid cardId, string? path, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return null;
        var code = card.JobId is { } jobId
            ? await _context.TsJobs.Where(j => j.Id == jobId).Select(j => j.Code).FirstAsync(cancellationToken)
            : card.Code;
        if (string.IsNullOrEmpty(code)) throw new JbValidationException("Link a Justin job to see its SharePoint folder.");

        var prefix = new string(code.TakeWhile(char.IsLetter).ToArray()).ToUpperInvariant();
        if (!(await _clients.GetClientsByPrefixAsync(cancellationToken)).TryGetValue(prefix, out var client))
            throw new JbValidationException($"There's no SharePoint folder for {code} yet.");

        var clientPath = $"{_jobsPath}/{client}";
        var folder = (await _graph.GetChildrenAsync(_siteId, clientPath, cancellationToken))
            .FirstOrDefault(i => i.IsFolder && StartsWithCode(i.Name, code))
            ?? throw new JbValidationException($"There's no SharePoint folder for {code} yet.");

        var sub = CleanPath(path);
        List<GraphDriveItem> items;
        try
        {
            items = await _graph.GetChildrenAsync(_siteId, $"{clientPath}/{folder.Name}{(sub.Length == 0 ? "" : "/" + sub)}", cancellationToken);
        }
        catch (GraphApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            throw new JbValidationException("That folder has moved or been deleted in SharePoint.");
        }
        return new JbFolderDto(folder.WebUrl, sub, items
            .OrderByDescending(i => i.IsFolder).ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
            .Select(i => new JbFileDto(i.Name, i.WebUrl, i.IsFolder, i.Size, i.LastModified))
            .ToList());
    }

    private static bool StartsWithCode(string name, string code)
        => name.StartsWith(code, StringComparison.OrdinalIgnoreCase) && (name.Length == code.Length || !char.IsLetterOrDigit(name[code.Length]));

    private static string CleanPath(string? path)
    {
        var parts = (path ?? "").Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Any(p => p is "." or ".." || p.Contains('\\'))) throw new JbValidationException("That folder isn't valid");
        return string.Join('/', parts);
    }
}
