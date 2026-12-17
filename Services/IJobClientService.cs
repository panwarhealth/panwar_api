namespace Panwar.Api.Services;

public interface IJobClientService
{
    Task<IReadOnlyDictionary<string, string>> GetClientsByPrefixAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<string, IReadOnlyList<string>>> GetJobFoldersByPrefixAsync(CancellationToken cancellationToken = default);
    void Invalidate();
}
