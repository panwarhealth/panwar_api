using Panwar.Api.Infrastructure.CloudflareR2;
using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Models.Enums;

namespace Panwar.Api.Services.JobBoard;

public interface IJbCardSettingsService
{
    Task<IReadOnlyList<JbJobOptionDto>> FindJobsAsync(string query, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<JbClientDto>> ClientsAsync(CancellationToken cancellationToken = default);
    Task<bool> LinkJobAsync(JbViewer viewer, Guid cardId, Guid? jobId, CancellationToken cancellationToken = default);
    Task<bool> SetShowOnScheduleAsync(JbViewer viewer, Guid cardId, bool on, CancellationToken cancellationToken = default);
    Task<bool> SetPrivateAsync(JbViewer viewer, Guid cardId, bool on, CancellationToken cancellationToken = default);
    Task<bool> SetAccessAsync(JbViewer viewer, Guid cardId, Guid personId, bool on, CancellationToken cancellationToken = default);
    Task<bool> SetFollowerAsync(JbViewer viewer, Guid cardId, Guid personId, bool on, CancellationToken cancellationToken = default);
    Task<bool> SetMirrorAsync(JbViewer viewer, Guid cardId, Guid listId, bool on, CancellationToken cancellationToken = default);
    Task<bool> AddLinkAsync(JbViewer viewer, Guid cardId, JbLinkWrite data, CancellationToken cancellationToken = default);
    Task<bool> RemoveLinkAsync(JbViewer viewer, Guid cardId, Guid linkId, CancellationToken cancellationToken = default);
    Task<string?> FileUrlAsync(JbViewer viewer, Guid cardId, Guid linkId, CancellationToken cancellationToken = default);
    Task<JbFinancialsDto?> FinancialsAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default);
}

public class JbCardSettingsService : IJbCardSettingsService
{
    private const int MaxJobResults = 8;

    private readonly AppDbContext _context;
    private readonly IJbCardFinder _cards;
    private readonly IJbChanges _changes;
    private readonly ICloudflareR2Service _files;

    public JbCardSettingsService(AppDbContext context, IJbCardFinder cards, IJbChanges changes, ICloudflareR2Service files)
    {
        _context = context;
        _cards = cards;
        _changes = changes;
        _files = files;
    }

    public async Task<IReadOnlyList<JbJobOptionDto>> FindJobsAsync(string query, CancellationToken cancellationToken = default)
    {
        var text = query.Trim().ToLower();
        if (text.Length == 0) return [];
        return await _context.TsJobs.AsNoTracking()
            .Where(j => !j.Archived && !j.IsLeave && (j.Code.ToLower().Contains(text) || j.Title.ToLower().Contains(text)))
            .OrderByDescending(j => j.OpenedOn).ThenBy(j => j.Code)
            .Take(MaxJobResults)
            .Select(j => new JbJobOptionDto(
                j.Id, j.Code, j.Title,
                new JbClientDto(j.Client.Id, j.Client.Name, j.Client.Color, j.Client.LogoUrl),
                _context.JbCards.Any(c => c.JobId == j.Id)))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<JbClientDto>> ClientsAsync(CancellationToken cancellationToken = default)
        => await _context.TsClients.AsNoTracking()
            .Where(c => !c.Archived)
            .OrderBy(c => c.Name)
            .Select(c => new JbClientDto(c.Id, c.Name, c.Color, c.LogoUrl))
            .ToListAsync(cancellationToken);

    public async Task<bool> LinkJobAsync(JbViewer viewer, Guid cardId, Guid? jobId, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return false;
        if (card.JobId == jobId) return true;

        if (jobId is null)
        {
            card.JobId = null;
            card.ShowOnSchedule = false;
            _changes.Add(viewer, card, JbActivityKind.Edited, "unlinked the Justin job");
            return await SaveAsync(card, cancellationToken);
        }

        var job = await _context.TsJobs.AsNoTracking().FirstOrDefaultAsync(j => j.Id == jobId, cancellationToken)
            ?? throw new JbValidationException("Pick a Justin job");
        if (await _context.JbCards.AnyAsync(c => c.JobId == jobId && c.Id != cardId, cancellationToken))
            throw new JbValidationException($"{job.Code} already has a card");

        card.JobId = job.Id;
        card.Code = job.Code;
        _changes.Add(viewer, card, JbActivityKind.Edited, $"linked Justin job {job.Code}");
        return await SaveAsync(card, cancellationToken);
    }

    public async Task<bool> SetShowOnScheduleAsync(JbViewer viewer, Guid cardId, bool on, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return false;
        if (on && card.JobId is null) throw new JbValidationException("Link a Justin job first.");
        if (card.ShowOnSchedule == on) return true;

        card.ShowOnSchedule = on;
        _changes.Add(viewer, card, JbActivityKind.Edited, on ? "turned on the checklist sync with Justin's scheduler" : "turned off the checklist sync with Justin's scheduler");
        return await SaveAsync(card, cancellationToken);
    }

    public async Task<bool> SetPrivateAsync(JbViewer viewer, Guid cardId, bool on, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return false;
        if (card.IsPrivate == on) return true;

        card.IsPrivate = on;
        if (on && !await _context.JbCardAccess.AnyAsync(a => a.CardId == cardId && a.PersonId == viewer.PersonId, cancellationToken))
            _context.JbCardAccess.Add(new JbCardAccess { CardId = cardId, PersonId = viewer.PersonId });
        _changes.Add(viewer, card, JbActivityKind.People, on ? "made the card private" : "made the card visible to everyone");
        return await SaveAsync(card, cancellationToken);
    }

    public async Task<bool> SetAccessAsync(JbViewer viewer, Guid cardId, Guid personId, bool on, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return false;

        var existing = await _context.JbCardAccess.FirstOrDefaultAsync(a => a.CardId == cardId && a.PersonId == personId, cancellationToken);
        if (on == existing is not null) return true;
        var name = await PersonNameAsync(personId, cancellationToken);
        if (on) _context.JbCardAccess.Add(new JbCardAccess { CardId = cardId, PersonId = personId });
        else _context.JbCardAccess.Remove(existing!);
        _changes.Add(viewer, card, JbActivityKind.People, on ? $"gave {name} access to the card" : $"removed {name}'s access to the card");
        return await SaveAsync(card, cancellationToken);
    }

    public async Task<bool> SetFollowerAsync(JbViewer viewer, Guid cardId, Guid personId, bool on, CancellationToken cancellationToken = default)
    {
        if (!viewer.IsAdmin) throw new JbValidationException("Only admins can add or remove followers.");
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return false;

        var existing = await _context.JbCardFollowers.FirstOrDefaultAsync(f => f.CardId == cardId && f.PersonId == personId, cancellationToken);
        if (on == existing is not null) return true;
        var name = await PersonNameAsync(personId, cancellationToken);
        if (on) _context.JbCardFollowers.Add(new JbCardFollower { CardId = cardId, PersonId = personId });
        else _context.JbCardFollowers.Remove(existing!);
        _changes.Add(viewer, card, JbActivityKind.People, on ? $"added {name} as a follower" : $"removed {name} as a follower");
        return await SaveAsync(card, cancellationToken);
    }

    public async Task<bool> SetMirrorAsync(JbViewer viewer, Guid cardId, Guid listId, bool on, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return false;

        var existing = await _context.JbCardMirrors.FirstOrDefaultAsync(m => m.CardId == cardId && m.ListId == listId, cancellationToken);
        if (on == existing is not null) return true;
        var list = await _context.JbLists.AsNoTracking().FirstOrDefaultAsync(l => l.Id == listId && !l.Archived, cancellationToken)
            ?? throw new JbValidationException("Pick a list");
        if (on && listId == card.ListId) throw new JbValidationException("The card is already in that list");

        if (on)
        {
            var last = await _context.JbCards.Where(c => c.ListId == listId).MaxAsync(c => (int?)c.SortOrder, cancellationToken) ?? -1;
            _context.JbCardMirrors.Add(new JbCardMirror { CardId = cardId, ListId = listId, SortOrder = last + 1 });
            if (list.PersonId is { } personId) _changes.Notify(viewer, card, JbNotificationKind.Move, [personId], "mirrored the card into your list");
        }
        else _context.JbCardMirrors.Remove(existing!);
        _changes.Add(viewer, card, JbActivityKind.Moved, on ? $"mirrored the card to {list.Name}" : $"removed the mirror from {list.Name}");
        return await SaveAsync(card, cancellationToken);
    }

    public async Task<bool> AddLinkAsync(JbViewer viewer, Guid cardId, JbLinkWrite data, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return false;

        var last = await _context.JbLinks.Where(l => l.CardId == cardId && l.CommentId == null).MaxAsync(l => (int?)l.SortOrder, cancellationToken) ?? -1;
        var link = JbLinks.Create(cardId, null, data, last + 1);
        _context.JbLinks.Add(link);
        _changes.Add(viewer, card, JbActivityKind.Edited, $"added the link {link.Title}");
        return await SaveAsync(card, cancellationToken);
    }

    public async Task<bool> RemoveLinkAsync(JbViewer viewer, Guid cardId, Guid linkId, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return false;

        var link = await _context.JbLinks.FirstOrDefaultAsync(l => l.Id == linkId && l.CardId == cardId && l.CommentId == null, cancellationToken);
        if (link is null) return false;
        _context.JbLinks.Remove(link);
        _changes.Add(viewer, card, JbActivityKind.Edited, $"removed the link {link.Title}");
        var saved = await SaveAsync(card, cancellationToken);
        if (saved && link.FileKey is not null) await _files.DeleteAsync(link.FileKey, cancellationToken);
        return saved;
    }

    public async Task<string?> FileUrlAsync(JbViewer viewer, Guid cardId, Guid linkId, CancellationToken cancellationToken = default)
    {
        if (await _cards.FindAsync(viewer, cardId, cancellationToken) is null) return null;
        var link = await _context.JbLinks.AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == linkId && l.CardId == cardId && l.FileKey != null, cancellationToken);
        return link is null ? null : await _files.GenerateDownloadUrlAsync(link.FileKey!, link.Title, cancellationToken);
    }

    public async Task<JbFinancialsDto?> FinancialsAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card?.JobId is not { } jobId) return null;

        var job = await _context.TsJobs.AsNoTracking()
            .Include(j => j.Tasks).ThenInclude(t => t.Task)
            .FirstAsync(j => j.Id == jobId, cancellationToken);
        var used = await _context.TsEntries.AsNoTracking()
            .Where(e => e.JobId == jobId)
            .GroupBy(e => new { e.TaskId, e.Task.Name })
            .Select(g => new { g.Key.TaskId, g.Key.Name, Hours = g.Sum(e => e.Hours) })
            .ToListAsync(cancellationToken);

        var rows = job.Tasks
            .Select(t => new JbFinanceRowDto(t.Task.Name, t.BudgetHours, used.FirstOrDefault(u => u.TaskId == t.TaskId)?.Hours ?? 0))
            .Concat(used.Where(u => job.Tasks.All(t => t.TaskId != u.TaskId)).Select(u => new JbFinanceRowDto(u.Name, null, u.Hours)))
            .OrderBy(r => r.Task)
            .ToList();
        return new JbFinancialsDto(new JbJobRefDto(job.Id, job.Code, job.Title), rows, job.QuoteNumber, job.PoNumber, job.InvoiceNumber);
    }

    private async Task<bool> SaveAsync(JbCard card, CancellationToken cancellationToken)
    {
        card.UpdatedAt = DateTime.UtcNow;
        await _changes.SaveAsync(cancellationToken);
        return true;
    }

    private async Task<string> PersonNameAsync(Guid personId, CancellationToken cancellationToken)
        => await _context.TsPeople.AsNoTracking().Where(p => p.Id == personId).Select(p => p.FirstName).FirstOrDefaultAsync(cancellationToken)
            ?? throw new JbValidationException("That person is no longer on the team");
}
