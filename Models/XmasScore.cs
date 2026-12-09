namespace Panwar.Api.Models;

public class XmasScore
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public int Score { get; set; }
    public DateTime CreatedAt { get; set; }
}
