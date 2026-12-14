using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;

namespace Panwar.Api.Services.JobBoard;

public interface IJbListService
{
    Task<IReadOnlyList<JbAdminListDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<JbAdminListDto> CreateAsync(JbListWriteRequest data, CancellationToken cancellationToken = default);
    Task<JbAdminListDto?> UpdateAsync(Guid listId, JbListWriteRequest data, CancellationToken cancellationToken = default);
    Task<bool> SetArchivedAsync(Guid listId, bool archived, CancellationToken cancellationToken = default);
    Task ReorderAsync(IReadOnlyList<Guid> listIds, CancellationToken cancellationToken = default);
}

public class JbListService : IJbListService
{
    private const int MaxName = 100;

    private readonly AppDbContext _context;

    public JbListService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<JbAdminListDto>> ListAsync(CancellationToken cancellationToken = default)
        => await _context.JbLists.AsNoTracking()
            .OrderBy(l => l.Archived).ThenBy(l => l.SortOrder)
            .Select(l => new JbAdminListDto(l.Id, l.Name, l.PersonId,
                l.Person == null ? null : (l.Person.FirstName + " " + l.Person.LastName).Trim(), l.SortOrder, l.Archived, l.Cards.Count(c => !c.Archived && !c.IsTemplate)))
            .ToListAsync(cancellationToken);

    public async Task<JbAdminListDto> CreateAsync(JbListWriteRequest data, CancellationToken cancellationToken = default)
    {
        var list = new JbList
        {
            Id = Guid.NewGuid(),
            Name = "",
            SortOrder = (await _context.JbLists.MaxAsync(l => (int?)l.SortOrder, cancellationToken) ?? -1) + 1,
            CreatedAt = DateTime.UtcNow
        };
        await ApplyAsync(list, data, cancellationToken);
        _context.JbLists.Add(list);
        await _context.SaveChangesAsync(cancellationToken);
        return (await ListAsync(cancellationToken)).First(l => l.Id == list.Id);
    }

    public async Task<JbAdminListDto?> UpdateAsync(Guid listId, JbListWriteRequest data, CancellationToken cancellationToken = default)
    {
        var list = await _context.JbLists.FirstOrDefaultAsync(l => l.Id == listId, cancellationToken);
        if (list is null) return null;
        await ApplyAsync(list, data, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return (await ListAsync(cancellationToken)).First(l => l.Id == listId);
    }

    public async Task<bool> SetArchivedAsync(Guid listId, bool archived, CancellationToken cancellationToken = default)
    {
        var list = await _context.JbLists.FirstOrDefaultAsync(l => l.Id == listId, cancellationToken);
        if (list is null) return false;
        list.Archived = archived;
        if (!archived) list.SortOrder = (await _context.JbLists.MaxAsync(l => (int?)l.SortOrder, cancellationToken) ?? -1) + 1;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task ReorderAsync(IReadOnlyList<Guid> listIds, CancellationToken cancellationToken = default)
    {
        var lists = await _context.JbLists.Where(l => !l.Archived).ToListAsync(cancellationToken);
        if (listIds.Distinct().Count() != lists.Count || lists.Any(l => !listIds.Contains(l.Id)))
            throw new JbValidationException("The lists changed, so reload and try again");
        var order = listIds.Select((id, index) => (id, index)).ToDictionary(x => x.id, x => x.index);
        foreach (var list in lists) list.SortOrder = order[list.Id];
        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task ApplyAsync(JbList list, JbListWriteRequest data, CancellationToken cancellationToken)
    {
        var name = data.Name.Trim();
        if (name.Length == 0 || name.Length > MaxName) throw new JbValidationException("Give the list a name");
        if (data.PersonId is { } personId && !await _context.TsPeople.AnyAsync(p => p.Id == personId && !p.Archived, cancellationToken))
            throw new JbValidationException("That person is no longer on the team");
        list.Name = name;
        list.PersonId = data.PersonId;
    }
}
