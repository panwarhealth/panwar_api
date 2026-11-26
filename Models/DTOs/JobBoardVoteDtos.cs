namespace Panwar.Api.Models.DTOs;

public sealed record JobBoardVoteDto(string Choice, string? Comment, string VoterName, DateTime UpdatedAt);

public sealed record JobBoardVoteResponse(JobBoardVoteDto? Mine, IReadOnlyList<JobBoardVoteDto>? All);

public class JobBoardVoteWriteRequest
{
    public string Choice { get; set; } = "";
    public string? Comment { get; set; }
}
