using Panwar.Api.Models.Enums;

namespace Panwar.Api.Models;

public class JbActivity
{
    public Guid Id { get; set; }
    public DateTime At { get; set; }
    public Guid? PersonId { get; set; }
    public JbActivityKind Kind { get; set; }
    public Guid? CardId { get; set; }
    public required string CardLabel { get; set; }
    public required string Text { get; set; }

    public TsPerson? Person { get; set; }
    public JbCard? Card { get; set; }
}
