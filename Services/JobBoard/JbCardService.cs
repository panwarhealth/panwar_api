using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Models.Enums;

namespace Panwar.Api.Services.JobBoard;

public interface IJbCardService
{
    Task<JbCardDto?> GetAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default);
    Task<JbCardDto> CreateAsync(JbViewer viewer, JbCardCreateRequest data, CancellationToken cancellationToken = default);
    Task CreateForJobAsync(JbViewer viewer, TsJob job, decimal quotedHours, CancellationToken cancellationToken = default);
    Task<JbCardDto?> EditAsync(JbViewer viewer, Guid cardId, JbCardEditRequest data, CancellationToken cancellationToken = default);
    Task<bool> MoveAsync(JbViewer viewer, Guid cardId, JbCardMoveRequest data, CancellationToken cancellationToken = default);
    Task<bool> SetArchivedAsync(JbViewer viewer, Guid cardId, bool archived, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<JbDeletedCardDto>> DeletedAsync(CancellationToken cancellationToken = default);
    Task<bool> RestoreAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default);
    Task<bool> MarkSeenAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<JbCardTemplateDto>> CardTemplatesAsync(CancellationToken cancellationToken = default);
    Task<bool> SetIsTemplateAsync(JbViewer viewer, Guid cardId, bool on, CancellationToken cancellationToken = default);
}

public class JbCardService : IJbCardService
{
    private const string JobCardList = "To be briefed";
    private const string JobCardTemplate = "Job Card Template";

    private const int MaxTitle = 500;
    private const int MaxDescription = 20000;

    private readonly AppDbContext _context;
    private readonly IJbCardFinder _cards;
    private readonly IJbChanges _changes;

    public JbCardService(AppDbContext context, IJbCardFinder cards, IJbChanges changes)
    {
        _context = context;
        _cards = cards;
        _changes = changes;
    }

    public async Task<JbCardDto?> GetAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default)
    {
        if (await _cards.FindAsync(viewer, cardId, cancellationToken) is null) return null;

        var card = await _context.JbCards.AsNoTracking().AsSplitQuery()
            .Include(c => c.List)
            .Include(c => c.Client)
            .Include(c => c.Job!).ThenInclude(j => j.Client)
            .Include(c => c.Steps)
            .Include(c => c.Tags).ThenInclude(t => t.Tag)
            .Include(c => c.Links.Where(l => l.CommentId == null))
            .Include(c => c.Access)
            .Include(c => c.Followers)
            .Include(c => c.Mirrors).ThenInclude(m => m.List)
            .FirstAsync(c => c.Id == cardId, cancellationToken);

        var seenAt = await _context.JbCardViews.AsNoTracking()
            .Where(v => v.CardId == cardId && v.PersonId == viewer.PersonId)
            .Select(v => (DateTime?)v.SeenAt)
            .FirstOrDefaultAsync(cancellationToken);

        var steps = card.Steps.OrderBy(s => s.SortOrder).ToList();
        var client = card.Job?.Client ?? card.Client;
        return new JbCardDto(
            card.Id, card.ListId, card.Code, card.Title, card.Description,
            client is null ? null : new JbClientDto(client.Id, client.Name, client.Color, client.LogoUrl),
            card.Job is null ? null : new JbJobRefDto(card.Job.Id, card.Job.Code, card.Job.Title),
            card.ShowOnSchedule, card.IsPrivate, card.IsTemplate, card.Archived, card.CreatedInJustin, card.CreatedAt,
            steps.LastOrDefault(s => s.DueDate is not null)?.DueDate,
            seenAt,
            steps.Select(JbSteps.ToDto).ToList(),
            card.Tags.Select(t => t.Tag.Name).Order().ToList(),
            card.Links.OrderBy(l => l.SortOrder).Select(JbLinks.ToDto).ToList(),
            card.Access.Select(a => a.PersonId).ToList(),
            JbFollowRules.Followers(
                card.Mirrors.Select(m => m.List.PersonId).Prepend(card.List.PersonId), steps, card.Followers.Select(f => f.PersonId)),
            card.Mirrors.Select(m => m.ListId).ToList());
    }

    public async Task<JbCardDto> CreateAsync(JbViewer viewer, JbCardCreateRequest data, CancellationToken cancellationToken = default)
    {
        if (!await _context.JbLists.AnyAsync(l => l.Id == data.ListId && !l.Archived, cancellationToken))
            throw new JbValidationException("Pick a list");

        var card = new JbCard
        {
            Id = Guid.NewGuid(),
            ListId = data.ListId,
            Title = CleanTitle(data.Title),
            SortOrder = await NextSortOrderAsync(data.ListId, cancellationToken),
            CreatedById = viewer.PersonId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        if (data.TemplateCardId is { } templateId) await CopyTemplateAsync(card, templateId, cancellationToken);
        _context.JbCards.Add(card);
        _changes.Add(viewer, card, JbActivityKind.Created, "created the card");
        await NotifyListPersonAsync(viewer, card, data.ListId, "added a card to your list", cancellationToken);
        await _changes.SaveAsync(cancellationToken);
        return (await GetAsync(viewer, card.Id, cancellationToken))!;
    }

    public async Task CreateForJobAsync(JbViewer viewer, TsJob job, decimal quotedHours, CancellationToken cancellationToken = default)
    {
        var lists = await _context.JbLists.Where(l => !l.Archived).OrderBy(l => l.SortOrder).Select(l => new { l.Id, l.Name })
            .ToListAsync(cancellationToken);
        var listId = (lists.FirstOrDefault(l => string.Equals(l.Name, JobCardList, StringComparison.OrdinalIgnoreCase)) ?? lists.FirstOrDefault())?.Id
            ?? throw new JbValidationException("Add a list to the job board first");
        var card = new JbCard
        {
            Id = Guid.NewGuid(),
            ListId = listId,
            Code = job.Code,
            Title = CleanTitle(job.Title),
            JobId = job.Id,
            CreatedInJustin = true,
            SortOrder = await NextSortOrderAsync(listId, cancellationToken),
            CreatedById = viewer.PersonId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        var templateId = await _context.JbCards
            .Where(c => c.IsTemplate && !c.Archived && c.Title.ToLower() == JobCardTemplate.ToLower())
            .Select(c => (Guid?)c.Id).FirstOrDefaultAsync(cancellationToken);
        if (templateId is { } id)
        {
            await CopyTemplateAsync(card, id, cancellationToken);
            card.ClientId = null;
            card.Description = JbQuotedHours.Fill(card.Description, quotedHours);
        }
        _context.JbCards.Add(card);
        _changes.Add(viewer, card, JbActivityKind.Created, $"created the card from job {job.Code} in Justin");
        await NotifyListPersonAsync(viewer, card, listId, "added a card to your list", cancellationToken);
        await _changes.SaveAsync(cancellationToken);
    }

    public async Task<JbCardDto?> EditAsync(JbViewer viewer, Guid cardId, JbCardEditRequest data, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return null;

        var title = CleanTitle(data.Title);
        var description = data.Description.Trim();
        if (description.Length > MaxDescription) throw new JbValidationException("That description is too long");
        var clientId = card.JobId is null ? data.ClientId : card.ClientId;
        if (clientId is not null && clientId != card.ClientId && !await _context.TsClients.AnyAsync(c => c.Id == clientId, cancellationToken))
            throw new JbValidationException("Pick a client");

        if (title == card.Title && description == card.Description && clientId == card.ClientId)
            return await GetAsync(viewer, cardId, cancellationToken);

        card.Title = title;
        card.Description = description;
        card.ClientId = clientId;
        card.UpdatedAt = DateTime.UtcNow;
        _changes.Add(viewer, card, JbActivityKind.Edited, JbActivityText.EditedDetails);
        await _changes.SaveAsync(cancellationToken);
        return await GetAsync(viewer, cardId, cancellationToken);
    }

    public async Task<bool> MoveAsync(JbViewer viewer, Guid cardId, JbCardMoveRequest data, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return false;

        var lists = await _context.JbLists.AsNoTracking()
            .Where(l => l.Id == data.ListId || l.Id == card.ListId)
            .ToDictionaryAsync(l => l.Id, cancellationToken);
        if (!lists.TryGetValue(data.ListId, out var target) || target.Archived) throw new JbValidationException("Pick a list");

        var others = await _context.JbCards
            .Where(c => c.ListId == data.ListId && c.Id != cardId && !c.Archived && !c.IsTemplate)
            .OrderBy(c => c.SortOrder)
            .ToListAsync(cancellationToken);
        others.Insert(Math.Clamp(data.Index, 0, others.Count), card);
        for (var i = 0; i < others.Count; i++) others[i].SortOrder = i;

        if (card.ListId != data.ListId)
        {
            _changes.Add(viewer, card, JbActivityKind.Moved, $"moved the card from {lists[card.ListId].Name} to {target.Name}");
            card.ListId = data.ListId;
            card.UpdatedAt = DateTime.UtcNow;
            if (target.PersonId is { } personId)
                _changes.Notify(viewer, card, JbNotificationKind.Move, [personId], "moved the card into your list");
        }
        await _changes.SaveAsync(cancellationToken);
        return true;
    }

    public async Task<bool> SetArchivedAsync(JbViewer viewer, Guid cardId, bool archived, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return false;
        if (card.Archived == archived) return true;

        card.Archived = archived;
        card.UpdatedAt = DateTime.UtcNow;
        if (!archived) card.SortOrder = await NextSortOrderAsync(card.ListId, cancellationToken);
        _changes.Add(viewer, card, JbActivityKind.Archived, archived ? "archived the card" : "restored the card");
        await _changes.SaveAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return false;

        card.DeletedAt = DateTime.UtcNow;
        card.DeletedById = viewer.PersonId;
        _changes.Add(viewer, card, JbActivityKind.Deleted, "deleted the card");
        await _changes.SaveAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<JbDeletedCardDto>> DeletedAsync(CancellationToken cancellationToken = default)
        => await _context.JbCards.IgnoreQueryFilters().AsNoTracking()
            .Where(c => c.DeletedAt != null)
            .OrderByDescending(c => c.DeletedAt)
            .Select(c => new JbDeletedCardDto(c.Id, c.Job != null ? c.Job.Code : c.Code, c.Job != null ? c.Job.Title : c.Title, c.List.Name, c.DeletedAt!.Value,
                c.DeletedBy == null ? null : (c.DeletedBy.FirstName + " " + c.DeletedBy.LastName).Trim()))
            .ToListAsync(cancellationToken);

    public async Task<bool> RestoreAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default)
    {
        var card = await _context.JbCards.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == cardId && c.DeletedAt != null, cancellationToken);
        if (card is null) return false;

        if (card.JobId is { } jobId && await _context.JbCards.AnyAsync(c => c.JobId == jobId, cancellationToken))
        {
            card.JobId = null;
            card.ShowOnSchedule = false;
        }
        card.DeletedAt = null;
        card.DeletedById = null;
        card.UpdatedAt = DateTime.UtcNow;
        card.SortOrder = await NextSortOrderAsync(card.ListId, cancellationToken);
        _changes.Add(viewer, card, JbActivityKind.Deleted, "restored the deleted card");
        await _changes.SaveAsync(cancellationToken);
        return true;
    }

    public async Task<bool> MarkSeenAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default)
    {
        if (await _cards.FindAsync(viewer, cardId, cancellationToken) is null) return false;

        var view = await _context.JbCardViews.FirstOrDefaultAsync(v => v.CardId == cardId && v.PersonId == viewer.PersonId, cancellationToken);
        if (view is null) _context.JbCardViews.Add(view = new JbCardView { CardId = cardId, PersonId = viewer.PersonId });
        view.SeenAt = DateTime.UtcNow;
        await _changes.SaveAsync(cancellationToken);
        await _context.JbNotifications
            .Where(n => n.CardId == cardId && n.PersonId == viewer.PersonId && n.ReadAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.ReadAt, DateTime.UtcNow), cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<JbCardTemplateDto>> CardTemplatesAsync(CancellationToken cancellationToken = default)
        => await _context.JbCards.AsNoTracking()
            .Where(c => c.IsTemplate && !c.Archived)
            .OrderBy(c => c.Title)
            .Select(c => new JbCardTemplateDto(c.Id, c.Title, c.Steps.Count()))
            .ToListAsync(cancellationToken);

    public async Task<bool> SetIsTemplateAsync(JbViewer viewer, Guid cardId, bool on, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return false;
        if (card.IsTemplate == on) return true;
        if (on && card.JobId is not null) throw new JbValidationException("Unlink the Justin job before making this a card template");

        card.IsTemplate = on;
        card.UpdatedAt = DateTime.UtcNow;
        _changes.Add(viewer, card, JbActivityKind.Edited, on ? "made the card a card template" : "turned the card template back into a card");
        await _changes.SaveAsync(cancellationToken);
        return true;
    }

    private async Task NotifyListPersonAsync(JbViewer viewer, JbCard card, Guid listId, string text, CancellationToken cancellationToken)
    {
        var personId = await _context.JbLists.Where(l => l.Id == listId).Select(l => l.PersonId).FirstOrDefaultAsync(cancellationToken);
        if (personId is { } id) _changes.Notify(viewer, card, JbNotificationKind.Move, [id], text);
    }

    private async Task CopyTemplateAsync(JbCard card, Guid templateId, CancellationToken cancellationToken)
    {
        var template = await _context.JbCards.AsNoTracking().AsSplitQuery()
            .Include(c => c.Steps)
            .Include(c => c.Links.Where(l => l.CommentId == null))
            .Include(c => c.Tags)
            .FirstOrDefaultAsync(c => c.Id == templateId && c.IsTemplate, cancellationToken)
            ?? throw new JbValidationException("Pick a card template");

        card.Description = template.Description;
        card.ClientId = template.ClientId;
        foreach (var step in template.Steps.OrderBy(s => s.SortOrder))
            card.Steps.Add(new JbStep { Id = Guid.NewGuid(), CardId = card.Id, Text = step.Text, PersonId = step.PersonId, SortOrder = step.SortOrder });
        foreach (var link in template.Links)
            card.Links.Add(new JbLink { Id = Guid.NewGuid(), CardId = card.Id, Title = link.Title, Url = link.Url, SortOrder = link.SortOrder, CreatedAt = DateTime.UtcNow });
        foreach (var tag in template.Tags)
            card.Tags.Add(new JbCardTag { CardId = card.Id, TagId = tag.TagId });
    }

    private async Task<int> NextSortOrderAsync(Guid listId, CancellationToken cancellationToken)
        => (await _context.JbCards.Where(c => c.ListId == listId).MaxAsync(c => (int?)c.SortOrder, cancellationToken) ?? -1) + 1;

    private static string CleanTitle(string value)
    {
        var title = value.Trim();
        if (title.Length == 0 || title.Length > MaxTitle) throw new JbValidationException("Give the card a title");
        return title;
    }
}
