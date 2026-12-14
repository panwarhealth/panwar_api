using Panwar.Api.Services.Timesheets;

namespace Panwar.Api.Services.JobBoard;

public sealed record JbViewer(Guid PersonId, string Name, bool IsAdmin);

public static class JbRoles
{
    public const string Admin = "job-board-admin";
    private const string Staff = "staff";
    private const string PortalAdmin = "panwar-admin";

    public static bool IsAdmin(IReadOnlyCollection<string> roles) => Has(roles, Admin) || Has(roles, PortalAdmin);

    public static bool CanOpen(IReadOnlyCollection<string> roles) => Has(roles, Staff) || IsAdmin(roles);

    private static bool Has(IReadOnlyCollection<string> roles, string role) => roles.Contains(role, StringComparer.OrdinalIgnoreCase);
}

public interface IJbViewerService
{
    Task<JbViewer?> GetAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken = default);
}

public class JbViewerService : IJbViewerService
{
    private readonly ITsViewerService _people;

    public JbViewerService(ITsViewerService people)
    {
        _people = people;
    }

    public async Task<JbViewer?> GetAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken = default)
    {
        if (!JbRoles.CanOpen(roles)) return null;
        var person = await _people.GetAsync(userId, roles, cancellationToken);
        return new JbViewer(person.PersonId, person.Name, JbRoles.IsAdmin(roles));
    }
}
