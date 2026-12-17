using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;

namespace Panwar.Api.Services.JobBoard;

public static class JbHolidays
{
    public static async Task<HashSet<DateOnly>> DatesAsync(AppDbContext context, CancellationToken cancellationToken)
        => (await context.TsPublicHolidays.AsNoTracking().Select(h => h.Date).Distinct().ToListAsync(cancellationToken)).ToHashSet();
}
