namespace Panwar.Api.Models;

public class JbCardFollower
{
    public Guid CardId { get; set; }
    public Guid PersonId { get; set; }

    public JbCard Card { get; set; } = null!;
    public TsPerson Person { get; set; } = null!;
}
