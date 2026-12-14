using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;

namespace Panwar.Api.Services.JobBoard;

public interface IJbCardFinder
{
    Task<JbCard?> FindAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default);
}

public class JbCardFinder : IJbCardFinder
{
    private readonly AppDbContext _context;

    public JbCardFinder(AppDbContext context)
    {
        _context = context;
    }

    public async Task<JbCard?> FindAsync(JbViewer viewer, Guid cardId, CancellationToken cancellationToken = default)
    {
        var card = await _context.JbCards.Where(c => c.Id == cardId).VisibleTo(viewer).FirstOrDefaultAsync(cancellationToken);
        if (card is null && await _context.JbCards.AnyAsync(c => c.Id == cardId, cancellationToken)) throw new JbNoAccessException();
        return card;
    }
}
