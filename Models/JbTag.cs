namespace Panwar.Api.Models;

public class JbTag
{
    public Guid Id { get; set; }
    public required string Name { get; set; }

    public ICollection<JbCardTag> Cards { get; set; } = new List<JbCardTag>();
}
