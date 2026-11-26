using Panwar.Api.Models.DTOs;

namespace Panwar.Api.Services;

public interface IJobBoardVoteService
{
    Task<JobBoardVoteResponse> GetAsync(Guid userId, bool includeAll, CancellationToken cancellationToken = default);
    Task<JobBoardVoteDto> SaveAsync(Guid userId, JobBoardVoteWriteRequest data, CancellationToken cancellationToken = default);
}

public class JobBoardVoteValidationException(string message) : Exception(message);
