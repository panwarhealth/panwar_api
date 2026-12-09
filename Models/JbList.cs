namespace Panwar.Api.Models;

public class JbList
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public Guid? PersonId { get; set; }
    public int SortOrder { get; set; }
    public bool Archived { get; set; }
    public string? TrelloId { get; set; }
    public DateTime CreatedAt { get; set; }

    public TsPerson? Person { get; set; }
    public ICollection<JbCard> Cards { get; set; } = new List<JbCard>();
}
