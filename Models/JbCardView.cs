namespace Panwar.Api.Models;

public class JbCardView
{
    public Guid CardId { get; set; }
    public Guid PersonId { get; set; }
    public DateTime SeenAt { get; set; }

    public JbCard Card { get; set; } = null!;
}
