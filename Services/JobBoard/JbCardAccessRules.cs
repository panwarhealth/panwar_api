using Panwar.Api.Models;

namespace Panwar.Api.Services.JobBoard;

public static class JbCardAccessRules
{
    public static IQueryable<JbCard> VisibleTo(this IQueryable<JbCard> cards, JbViewer viewer)
        => viewer.IsAdmin
            ? cards
            : cards.Where(c => !c.IsPrivate || c.Access.Any(a => a.PersonId == viewer.PersonId));
}
