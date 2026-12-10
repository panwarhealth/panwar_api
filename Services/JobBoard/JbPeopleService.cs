using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Services.Timesheets;

namespace Panwar.Api.Services.JobBoard;

public interface IJbPeopleService
{
    Task<IReadOnlyList<JbPersonDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<Guid, bool>> AudienceAsync(CancellationToken cancellationToken = default);
}

public class JbPeopleService : IJbPeopleService
{
    private sealed record Person(Guid Id, string Name, bool IsContractor, string[]? Roles);

    private readonly AppDbContext _context;
    private readonly IEmployeeRoleService _roles;

    public JbPeopleService(AppDbContext context, IEmployeeRoleService roles)
    {
        _context = context;
        _roles = roles;
    }

    public async Task<IReadOnlyList<JbPersonDto>> ListAsync(CancellationToken cancellationToken = default)
        => (await LoadAsync(cancellationToken))
            .Select(p => new JbPersonDto(p.Id, p.Name, p.IsContractor, p.Roles is not null && JbRoles.CanOpen(p.Roles)))
            .Where(p => p.HasAccess || p.IsContractor)
            .ToList();

    public async Task<IReadOnlyDictionary<Guid, bool>> AudienceAsync(CancellationToken cancellationToken = default)
        => (await LoadAsync(cancellationToken))
            .Where(p => p.Roles is not null && JbRoles.CanOpen(p.Roles))
            .ToDictionary(p => p.Id, p => JbRoles.IsAdmin(p.Roles!));

    private async Task<List<Person>> LoadAsync(CancellationToken cancellationToken)
    {
        var rolesByEmail = await _roles.GetRolesByEmailAsync(cancellationToken);
        var people = await _context.TsPeople.AsNoTracking()
            .Where(p => !p.Archived && !p.IsPlaceholder)
            .OrderBy(p => p.FirstName).ThenBy(p => p.LastName)
            .ToListAsync(cancellationToken);
        return people
            .Select(p => new Person(p.Id, TsNames.Full(p), p.IsContractor, p.Email is null ? null : rolesByEmail.GetValueOrDefault(p.Email)))
            .ToList();
    }
}
