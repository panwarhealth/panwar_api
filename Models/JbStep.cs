namespace Panwar.Api.Models;

public class JbStep
{
    public Guid Id { get; set; }
    public Guid CardId { get; set; }
    public required string Text { get; set; }
    public Guid? PersonId { get; set; }
    public DateOnly? DueDate { get; set; }
    public DateTime? DoneAt { get; set; }
    public Guid? DoneById { get; set; }
    public int SortOrder { get; set; }
    public string? TrelloId { get; set; }

    public JbCard Card { get; set; } = null!;
    public TsPerson? Person { get; set; }
    public TsPerson? DoneBy { get; set; }
}
