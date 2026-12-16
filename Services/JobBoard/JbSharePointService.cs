using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Panwar.Api.Data;
using Panwar.Api.Models.DTOs;

namespace Panwar.Api.Services.JobBoard;

public interface IJbSharePointService
{
    Task<JbFolderDto?> FolderAsync(JbViewer viewer, Guid cardId, string? path, CancellationToken cancellationToken = default);
    Task<JbFolderDto?> CreateFolderAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default);
}

public class JbSharePointService : IJbSharePointService
{
    private readonly AppDbContext _context;
    private readonly IJbCardFinder _cards;
    private readonly IJobFolderService _folders;
    private readonly IGraphService _graph;
    private readonly string _siteId;

    public JbSharePointService(AppDbContext context, IJbCardFinder cards, IJobFolderService folders, IGraphService graph, IConfiguration configuration)
    {
        _context = context;
        _cards = cards;
        _folders = folders;
        _graph = graph;
        _siteId = configuration["SHAREPOINT_SITE_ID"] ?? throw new InvalidOperationException("SHAREPOINT_SITE_ID not configured");
    }

    public async Task<JbFolderDto?> FolderAsync(JbViewer viewer, Guid cardId, string? path, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return null;
        var code = card.JobId is { } jobId
            ? await _context.TsJobs.Where(j => j.Id == jobId).Select(j => j.Code).FirstAsync(cancellationToken)
            : card.Code;
        if (string.IsNullOrEmpty(code)) throw new JbValidationException("Link a Justin job to see its SharePoint folder.");

        var folder = await _folders.FindAsync(code, cancellationToken)
            ?? throw new JbValidationException($"There's no SharePoint folder for {code} yet.");

        var sub = CleanPath(path);
        List<GraphDriveItem> items;
        try
        {
            items = await _graph.GetChildrenAsync(_siteId, $"{folder.Path}{(sub.Length == 0 ? "" : "/" + sub)}", cancellationToken);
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

    public async Task<JbFolderDto?> CreateFolderAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return null;
        var job = card.JobId is { } jobId
            ? await _context.TsJobs.Where(j => j.Id == jobId).Select(j => new { j.Code, j.Title, ClientId = (Guid?)j.ClientId }).FirstAsync(cancellationToken)
            : new { Code = card.Code ?? "", card.Title, card.ClientId };
        if (string.IsNullOrEmpty(job.Code)) throw new JbValidationException("Link a Justin job to create its SharePoint folder.");

        var client = await _context.TsClients.Where(c => c.Id == job.ClientId).Select(c => c.Name).FirstOrDefaultAsync(cancellationToken);
        await _folders.CreateAsync(job.Code, job.Title, client, cancellationToken);
        return await FolderAsync(viewer, cardId, null, cancellationToken);
    }

    private static string CleanPath(string? path)
    {
        var parts = (path ?? "").Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Any(p => p is "." or ".." || p.Contains('\\'))) throw new JbValidationException("That folder isn't valid");
        return string.Join('/', parts);
    }
}
