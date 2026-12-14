namespace Panwar.Api.Models;

public class JbComment
{
    public Guid Id { get; set; }
    public Guid CardId { get; set; }
    public Guid? PersonId { get; set; }
    public string? AuthorName { get; set; }
    public required string Body { get; set; }
    public List<Guid> MentionIds { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime? EditedAt { get; set; }
    public string? TrelloId { get; set; }

    public JbCard Card { get; set; } = null!;
    public TsPerson? Person { get; set; }
    public ICollection<JbReaction> Reactions { get; set; } = new List<JbReaction>();
    public ICollection<JbLink> Attachments { get; set; } = new List<JbLink>();
}
