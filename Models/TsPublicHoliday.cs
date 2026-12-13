namespace Panwar.Api.Models;

public class TsPublicHoliday
{
    public Guid Id { get; set; }
    public DateOnly Date { get; set; }
    public required string State { get; set; }
    public required string Name { get; set; }
}
