using Panwar.Api.Models.Enums;

namespace Panwar.Api.Models;

public class JbPersonSetting
{
    public Guid PersonId { get; set; }
    public JbLook Look { get; set; }
    public string? CalendarToken { get; set; }
}
