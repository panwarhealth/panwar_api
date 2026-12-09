namespace Panwar.Api.Models;

public class JbReaction
{
    public Guid CommentId { get; set; }
    public Guid PersonId { get; set; }
    public required string Emoji { get; set; }

    public JbComment Comment { get; set; } = null!;
    public TsPerson Person { get; set; } = null!;
}
