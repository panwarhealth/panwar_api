using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.Enums;

namespace Panwar.Api.Services.Timesheets;

public sealed record TsViewer(Guid PersonId, string Name, TsLevel Level)
{
    public bool IsAdmin => Level == TsLevel.Admin;
    public bool IsManager => Level >= TsLevel.Manager;
}

public interface ITsViewerService
{
    Task<TsViewer> GetAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken = default);
}

public static class TsRoles
{
    public const string Admin = "timesheets-admin";
    public const string Manager = "timesheets-manager";
    private const string PortalAdmin = "panwar-admin";

    public static TsLevel LevelFor(IReadOnlyCollection<string> roles)
    {
        bool Has(string role) => roles.Contains(role, StringComparer.OrdinalIgnoreCase);
        if (Has(Admin) || Has(PortalAdmin)) return TsLevel.Admin;
        return Has(Manager) ? TsLevel.Manager : TsLevel.Member;
    }
}

public class TsViewerService : ITsViewerService
{
    private readonly AppDbContext _context;
    private readonly ITsPersonDirectory _directory;

    public TsViewerService(AppDbContext context, ITsPersonDirectory directory)
    {
        _context = context;
        _directory = directory;
    }

    public async Task<TsViewer> GetAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users.AsNoTracking().FirstAsync(u => u.Id == userId, cancellationToken);
        var person = await _directory.EnsureAsync(user.Email, user.Name, cancellationToken);
        return new TsViewer(person.Id, TsNames.Full(person), TsRoles.LevelFor(roles));
    }
}

public static class TsNames
{
    public static string Full(TsPerson person) => $"{person.FirstName} {person.LastName}".Trim();

    public static string Job(TsJob job) => $"[{job.Code}] {job.Title}";
}
