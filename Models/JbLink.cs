namespace Panwar.Api.Models;

public class JbLink
{
    public Guid Id { get; set; }
    public Guid CardId { get; set; }
    public Guid? CommentId { get; set; }
    public required string Title { get; set; }
    public required string Url { get; set; }
    public int SortOrder { get; set; }
    public string? FileKey { get; set; }
    public string? TrelloId { get; set; }
    public DateTime CreatedAt { get; set; }

    public JbCard Card { get; set; } = null!;
    public JbComment? Comment { get; set; }
}
