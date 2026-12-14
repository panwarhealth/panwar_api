namespace Panwar.Api.Models;

public class JbTemplateStep
{
    public Guid Id { get; set; }
    public Guid TemplateId { get; set; }
    public required string Text { get; set; }
    public int GapDays { get; set; }
    public int SortOrder { get; set; }

    public JbTemplate Template { get; set; } = null!;
}
