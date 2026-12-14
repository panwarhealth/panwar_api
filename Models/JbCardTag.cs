namespace Panwar.Api.Models;

public class JbCardTag
{
    public Guid CardId { get; set; }
    public Guid TagId { get; set; }

    public JbCard Card { get; set; } = null!;
    public JbTag Tag { get; set; } = null!;
}
