using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Services.Timesheets;

namespace Panwar.Api.Services.JobBoard;

public interface IJbPeopleService
{
    Task<IReadOnlyList<JbPersonDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlySet<Guid>> WithAccessAsync(CancellationToken cancellationToken = default);
}

public class JbPeopleService : IJbPeopleService
{
    private readonly AppDbContext _context;
    private readonly IEmployeeRoleService _roles;

    public JbPeopleService(AppDbContext context, IEmployeeRoleService roles)
    {
        _context = context;
        _roles = roles;
    }

    public async Task<IReadOnlyList<JbPersonDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var rolesByEmail = await _roles.GetRolesByEmailAsync(cancellationToken);
        var people = await _context.TsPeople.AsNoTracking()
            .Where(p => !p.Archived && !p.IsPlaceholder)
            .OrderBy(p => p.FirstName).ThenBy(p => p.LastName)
            .ToListAsync(cancellationToken);

        return people
            .Select(p => new JbPersonDto(p.Id, TsNames.Full(p), p.IsContractor, HasAccess(rolesByEmail, p.Email)))
            .Where(p => p.HasAccess || p.IsContractor)
            .ToList();
    }

    public async Task<IReadOnlySet<Guid>> WithAccessAsync(CancellationToken cancellationToken = default)
        => (await ListAsync(cancellationToken)).Where(p => p.HasAccess).Select(p => p.Id).ToHashSet();

    private static bool HasAccess(IReadOnlyDictionary<string, string[]> rolesByEmail, string? email)
        => email is not null && rolesByEmail.TryGetValue(email, out var roles) && JbRoles.CanOpen(roles);
}
