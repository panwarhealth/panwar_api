using Panwar.Api.Models.Enums;

namespace Panwar.Api.Models;

public class JbNotifySetting
{
    public Guid PersonId { get; set; }
    public JbNotificationKind Kind { get; set; }
    public bool Bell { get; set; }
    public bool Email { get; set; }
}
