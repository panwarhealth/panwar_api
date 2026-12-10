using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Models.Enums;

namespace Panwar.Api.Services.JobBoard;

public interface IJbTagService
{
    Task<IReadOnlyList<JbTagDto>> ListAsync(JbViewer viewer, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>?> AddAsync(JbViewer viewer, Guid cardId, string name, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>?> RemoveAsync(JbViewer viewer, Guid cardId, string name, CancellationToken cancellationToken = default);
}

public class JbTagService : IJbTagService
{
    private const int MaxName = 60;

    private readonly AppDbContext _context;
    private readonly IJbCardFinder _cards;
    private readonly IJbChanges _changes;

    public JbTagService(AppDbContext context, IJbCardFinder cards, IJbChanges changes)
    {
        _context = context;
        _cards = cards;
        _changes = changes;
    }

    public async Task<IReadOnlyList<JbTagDto>> ListAsync(JbViewer viewer, CancellationToken cancellationToken = default)
    {
        var visible = _context.JbCards.Where(c => !c.Archived && !c.IsTemplate).VisibleTo(viewer).Select(c => c.Id);
        return await _context.JbTags.AsNoTracking()
            .OrderBy(t => t.Name)
            .Select(t => new JbTagDto(t.Name, t.Cards.Count(c => visible.Contains(c.CardId))))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>?> AddAsync(JbViewer viewer, Guid cardId, string name, CancellationToken cancellationToken = default)
    {
        var card = await LoadAsync(viewer, cardId, cancellationToken);
        if (card is null) return null;
        var clean = name.Trim();
        if (clean.Length == 0 || clean.Length > MaxName) throw new JbValidationException("Tags can be up to 60 characters");

        var tag = await _context.JbTags.FirstOrDefaultAsync(t => t.Name.ToLower() == clean.ToLower(), cancellationToken);
        if (tag is null) _context.JbTags.Add(tag = new JbTag { Id = Guid.NewGuid(), Name = clean });
        if (card.Tags.All(t => t.TagId != tag.Id))
        {
            card.Tags.Add(new JbCardTag { CardId = cardId, Tag = tag });
            _changes.Add(viewer, card, JbActivityKind.Edited, $"added the tag {tag.Name}");
            await _changes.SaveAsync(cancellationToken);
        }
        return Names(card);
    }

    public async Task<IReadOnlyList<string>?> RemoveAsync(JbViewer viewer, Guid cardId, string name, CancellationToken cancellationToken = default)
    {
        var card = await LoadAsync(viewer, cardId, cancellationToken);
        if (card is null) return null;

        var link = card.Tags.FirstOrDefault(t => string.Equals(t.Tag.Name, name.Trim(), StringComparison.OrdinalIgnoreCase));
        if (link is not null)
        {
            card.Tags.Remove(link);
            _changes.Add(viewer, card, JbActivityKind.Edited, $"removed the tag {link.Tag.Name}");
            await _changes.SaveAsync(cancellationToken);
        }
        return Names(card);
    }

    private async Task<JbCard?> LoadAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is not null)
            await _context.Entry(card).Collection(c => c.Tags).Query().Include(t => t.Tag).LoadAsync(cancellationToken);
        return card;
    }

    private static IReadOnlyList<string> Names(JbCard card) => card.Tags.Select(t => t.Tag.Name).Order().ToList();
}
