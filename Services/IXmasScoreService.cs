using Panwar.Api.Models.DTOs;

namespace Panwar.Api.Services;

public interface IXmasScoreService
{
    Task<IReadOnlyList<XmasScoreDto>> TopAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<XmasScoreDto>> SubmitAsync(XmasScoreWriteRequest data, CancellationToken cancellationToken = default);
}

public class XmasScoreValidationException(string message) : Exception(message);
