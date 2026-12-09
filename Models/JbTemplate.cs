namespace Panwar.Api.Models;

public class JbTemplate
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<JbTemplateStep> Steps { get; set; } = new List<JbTemplateStep>();
}
