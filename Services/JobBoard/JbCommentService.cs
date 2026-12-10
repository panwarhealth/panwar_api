using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Models.Enums;

namespace Panwar.Api.Services.JobBoard;

public interface IJbCommentService
{
    Task<JbFeedDto?> FeedAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default);
    Task<JbCommentDto?> AddAsync(JbViewer viewer, Guid cardId, JbCommentWriteRequest data, CancellationToken cancellationToken = default);
    Task<JbCommentDto?> EditAsync(JbViewer viewer, Guid commentId, JbCommentWriteRequest data, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(JbViewer viewer, Guid commentId, CancellationToken cancellationToken = default);
    Task<JbCommentDto?> ReactAsync(JbViewer viewer, Guid commentId, string emoji, CancellationToken cancellationToken = default);
}

public class JbCommentService : IJbCommentService
{
    private const int MaxBody = 10000;
    private const int MaxEmoji = 16;
    private const int MaxAttachments = 20;

    private readonly AppDbContext _context;
    private readonly IJbCardFinder _cards;
    private readonly IJbChanges _changes;

    public JbCommentService(AppDbContext context, IJbCardFinder cards, IJbChanges changes)
    {
        _context = context;
        _cards = cards;
        _changes = changes;
    }

    public async Task<JbFeedDto?> FeedAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default)
    {
        if (await _cards.FindAsync(viewer, cardId, cancellationToken) is null) return null;

        var comments = await _context.JbComments.AsNoTracking().AsSplitQuery()
            .Include(c => c.Reactions)
            .Include(c => c.Attachments)
            .Where(c => c.CardId == cardId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
        var activity = await _context.JbActivities.AsNoTracking()
            .Where(a => a.CardId == cardId && a.Kind != JbActivityKind.Comment)
            .OrderBy(a => a.At)
            .Select(a => new JbCardActivityDto(a.Id, a.At, a.PersonId, a.Text))
            .ToListAsync(cancellationToken);
        return new JbFeedDto(comments.Select(ToDto).ToList(), activity);
    }

    public async Task<JbCommentDto?> AddAsync(JbViewer viewer, Guid cardId, JbCommentWriteRequest data, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return null;
        if (data.Attachments.Count > MaxAttachments) throw new JbValidationException("That's too many attachments for one comment");

        var comment = new JbComment
        {
            Id = Guid.NewGuid(),
            CardId = cardId,
            PersonId = viewer.PersonId,
            Body = CleanBody(data.Body, data.Attachments.Count > 0),
            MentionIds = await KnownPeopleAsync(data.MentionIds, cancellationToken),
            CreatedAt = DateTime.UtcNow
        };
        for (var i = 0; i < data.Attachments.Count; i++)
            comment.Attachments.Add(JbLinks.Create(cardId, comment.Id, data.Attachments[i], i));
        _context.JbComments.Add(comment);
        _changes.Add(viewer, card, JbActivityKind.Comment, "commented", comment.Id);
        _changes.Notify(viewer, card, JbNotificationKind.Tag, comment.MentionIds, "tagged you", comment.Id);
        card.UpdatedAt = DateTime.UtcNow;
        await _changes.SaveAsync(cancellationToken);
        return ToDto(comment);
    }

    public async Task<JbCommentDto?> EditAsync(JbViewer viewer, Guid commentId, JbCommentWriteRequest data, CancellationToken cancellationToken = default)
    {
        var comment = await LoadOwnAsync(viewer, commentId, cancellationToken);
        if (comment is null) return null;

        var before = comment.MentionIds;
        comment.Body = CleanBody(data.Body, comment.Attachments.Count > 0);
        comment.MentionIds = await KnownPeopleAsync(data.MentionIds, cancellationToken);
        comment.EditedAt = DateTime.UtcNow;
        var card = await _context.JbCards.FirstAsync(c => c.Id == comment.CardId, cancellationToken);
        _changes.Notify(viewer, card, JbNotificationKind.Tag, comment.MentionIds.Except(before), "tagged you", comment.Id);
        await _changes.SaveAsync(cancellationToken);
        return ToDto(comment);
    }

    public async Task<bool> DeleteAsync(JbViewer viewer, Guid commentId, CancellationToken cancellationToken = default)
    {
        var comment = await LoadOwnAsync(viewer, commentId, cancellationToken);
        if (comment is null) return false;

        _context.JbComments.Remove(comment);
        await _changes.SaveAsync(cancellationToken);
        return true;
    }

    public async Task<JbCommentDto?> ReactAsync(JbViewer viewer, Guid commentId, string emoji, CancellationToken cancellationToken = default)
    {
        var comment = await LoadAsync(viewer, commentId, cancellationToken);
        if (comment is null) return null;
        var value = emoji.Trim();
        if (value.Length == 0 || value.Length > MaxEmoji) throw new JbValidationException("Pick a reaction");

        var mine = comment.Reactions.FirstOrDefault(r => r.PersonId == viewer.PersonId && r.Emoji == value);
        if (mine is null) comment.Reactions.Add(new JbReaction { CommentId = commentId, PersonId = viewer.PersonId, Emoji = value });
        else comment.Reactions.Remove(mine);
        await _changes.SaveAsync(cancellationToken);
        return ToDto(comment);
    }

    private async Task<JbComment?> LoadAsync(JbViewer viewer, Guid commentId, CancellationToken cancellationToken)
    {
        var comment = await _context.JbComments
            .Include(c => c.Reactions)
            .Include(c => c.Attachments)
            .FirstOrDefaultAsync(c => c.Id == commentId, cancellationToken);
        if (comment is null || await _cards.FindAsync(viewer, comment.CardId, cancellationToken) is null) return null;
        return comment;
    }

    private async Task<JbComment?> LoadOwnAsync(JbViewer viewer, Guid commentId, CancellationToken cancellationToken)
    {
        var comment = await LoadAsync(viewer, commentId, cancellationToken);
        if (comment is not null && comment.PersonId != viewer.PersonId)
            throw new JbValidationException("You can only change your own comments");
        return comment;
    }

    private async Task<List<Guid>> KnownPeopleAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.Distinct().ToList();
        return wanted.Count == 0
            ? []
            : await _context.TsPeople.AsNoTracking().Where(p => wanted.Contains(p.Id)).Select(p => p.Id).ToListAsync(cancellationToken);
    }

    private static string CleanBody(string value, bool hasAttachments)
    {
        var body = value.Trim();
        if (body.Length > MaxBody) throw new JbValidationException("That comment is too long");
        if (body.Length == 0 && !hasAttachments) throw new JbValidationException("Write a comment first");
        return body;
    }

    private static JbCommentDto ToDto(JbComment c) => new(
        c.Id, c.PersonId, c.AuthorName, c.Body, c.MentionIds, c.CreatedAt, c.EditedAt,
        c.Reactions.GroupBy(r => r.Emoji).Select(g => new JbReactionDto(g.Key, g.Select(r => r.PersonId).ToList())).ToList(),
        c.Attachments.OrderBy(a => a.SortOrder).Select(JbLinks.ToDto).ToList());
}
