using Panwar.Api.Models.Enums;

namespace Panwar.Api.Models;

public class JbNotification
{
    public Guid Id { get; set; }
    public Guid PersonId { get; set; }
    public JbNotificationKind Kind { get; set; }
    public Guid CardId { get; set; }
    public Guid? CommentId { get; set; }
    public Guid? StepId { get; set; }
    public Guid? ActorId { get; set; }
    public required string Text { get; set; }
    public DateOnly? ReminderOn { get; set; }
    public bool InBell { get; set; }
    public bool Email { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime? EmailedAt { get; set; }

    public TsPerson Person { get; set; } = null!;
    public TsPerson? Actor { get; set; }
    public JbCard Card { get; set; } = null!;
}
