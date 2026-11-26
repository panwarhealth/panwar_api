namespace Panwar.Api.Models;

public class JobBoardStyleVote
{
    public Guid UserId { get; set; }
    public required string Choice { get; set; }
    public string? Comment { get; set; }
    public DateTime UpdatedAt { get; set; }

    public AppUser User { get; set; } = null!;
}
