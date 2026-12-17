namespace Panwar.Api.Models;

public class JbCard
{
    public Guid Id { get; set; }
    public Guid ListId { get; set; }
    public string? Code { get; set; }
    public required string Title { get; set; }
    public string Description { get; set; } = "";
    public Guid? ClientId { get; set; }
    public Guid? JobId { get; set; }
    public bool ShowOnSchedule { get; set; }
    public bool IsPrivate { get; set; }
    public bool IsTemplate { get; set; }
    public bool Archived { get; set; }
    public int SortOrder { get; set; }
    public bool CreatedInJustin { get; set; }
    public Guid? CreatedById { get; set; }
    public string? TrelloId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedById { get; set; }

    public JbList List { get; set; } = null!;
    public TsClient? Client { get; set; }
    public TsJob? Job { get; set; }
    public TsPerson? CreatedBy { get; set; }
    public TsPerson? DeletedBy { get; set; }
    public ICollection<JbStep> Steps { get; set; } = new List<JbStep>();
    public ICollection<JbComment> Comments { get; set; } = new List<JbComment>();
    public ICollection<JbLink> Links { get; set; } = new List<JbLink>();
    public ICollection<JbCardTag> Tags { get; set; } = new List<JbCardTag>();
    public ICollection<JbCardMirror> Mirrors { get; set; } = new List<JbCardMirror>();
    public ICollection<JbCardAccess> Access { get; set; } = new List<JbCardAccess>();
    public ICollection<JbCardFollower> Followers { get; set; } = new List<JbCardFollower>();
}
