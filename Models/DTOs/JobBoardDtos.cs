using Panwar.Api.Models.Enums;

namespace Panwar.Api.Models.DTOs;

public sealed record JbPersonDto(Guid Id, string Name, bool IsContractor, bool HasAccess);

public sealed record JbClientDto(Guid Id, string Name, string? Color, string? LogoUrl);

public sealed record JbTileDto(
    Guid Id,
    Guid ListId,
    int SortOrder,
    string? Code,
    string Title,
    JbClientDto? Client,
    bool IsPrivate,
    int StepsTotal,
    int StepsDone,
    int StepsLate,
    DateOnly? NextDue,
    int CommentCount,
    IReadOnlyList<Guid> PersonIds,
    IReadOnlyList<string> Tags,
    IReadOnlyList<Guid> MirrorListIds,
    bool Archived);

public sealed record JbListDto(Guid Id, string Name, Guid? PersonId, int SortOrder);

public sealed record JbBoardDto(
    Guid MeId,
    bool IsAdmin,
    JbLook Look,
    IReadOnlyList<JbListDto> Lists,
    IReadOnlyList<JbTileDto> Cards,
    IReadOnlyList<JbPersonDto> People,
    IReadOnlyList<DateOnly> Holidays);

public sealed record JbStepDto(Guid Id, string Text, Guid? PersonId, DateOnly? DueDate, DateTime? DoneAt, int SortOrder);

public sealed record JbLinkDto(Guid Id, string Title, string Url, bool IsFile);

public sealed record JbJobRefDto(Guid Id, string Code, string Title);

public sealed record JbFollowerDto(Guid PersonId, JbFollowReason Reason);

public sealed record JbCardDto(
    Guid Id,
    Guid ListId,
    string? Code,
    string Title,
    string Description,
    JbClientDto? Client,
    JbJobRefDto? Job,
    bool ShowOnSchedule,
    bool IsPrivate,
    bool IsTemplate,
    bool Archived,
    bool CreatedInJustin,
    DateTime CreatedAt,
    DateOnly? DueDate,
    DateTime? SeenAt,
    IReadOnlyList<JbStepDto> Steps,
    IReadOnlyList<string> Tags,
    IReadOnlyList<JbLinkDto> Links,
    IReadOnlyList<Guid> AccessIds,
    IReadOnlyList<JbFollowerDto> Followers,
    IReadOnlyList<Guid> MirrorListIds);

public class JbCardCreateRequest
{
    public Guid ListId { get; set; }
    public string Title { get; set; } = "";
    public Guid? TemplateCardId { get; set; }
}

public sealed record JbCardTemplateDto(Guid Id, string Title, int Steps);

public sealed record JbDeletedCardDto(Guid Id, string? Code, string Title, string ListName, DateTime DeletedAt, string? DeletedBy);

public class JbCardEditRequest
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public Guid? ClientId { get; set; }
}

public class JbCardMoveRequest
{
    public Guid ListId { get; set; }
    public int Index { get; set; }
}

public class JbArchiveRequest
{
    public bool Archived { get; set; }
}

public class JbStepWriteRequest
{
    public string Text { get; set; } = "";
    public Guid? PersonId { get; set; }
    public DateOnly? DueDate { get; set; }
}

public class JbStepDoneRequest
{
    public bool Done { get; set; }
}

public class JbStepOrderRequest
{
    public List<Guid> Ids { get; set; } = [];
}

public class JbShiftRequest
{
    public int Days { get; set; }
}

public sealed record JbShiftPromptDto(Guid StepId, string StepText, int Days, int LaterSteps);

public sealed record JbMovePromptDto(Guid ListId, string ListName);

public sealed record JbStepResultDto(IReadOnlyList<JbStepDto> Steps, JbShiftPromptDto? Shift, JbMovePromptDto? Move);

public sealed record JbReactionDto(string Emoji, IReadOnlyList<Guid> PersonIds);

public sealed record JbCommentDto(
    Guid Id,
    Guid? PersonId,
    string? AuthorName,
    string Body,
    IReadOnlyList<Guid> MentionIds,
    DateTime CreatedAt,
    DateTime? EditedAt,
    IReadOnlyList<JbReactionDto> Reactions,
    IReadOnlyList<JbLinkDto> Attachments);

public sealed record JbCardActivityDto(Guid Id, DateTime At, Guid? PersonId, string Text);

public sealed record JbFeedDto(IReadOnlyList<JbCommentDto> Comments, IReadOnlyList<JbCardActivityDto> Activity);

public class JbLinkWrite
{
    public string Title { get; set; } = "";
    public string Url { get; set; } = "";
}

public class JbCommentWriteRequest
{
    public string Body { get; set; } = "";
    public List<Guid> MentionIds { get; set; } = [];
    public List<JbLinkWrite> Attachments { get; set; } = [];
}

public class JbReactRequest
{
    public string Emoji { get; set; } = "";
}

public sealed record JbTagDto(string Name, int Cards);

public class JbTagRequest
{
    public string Name { get; set; } = "";
}

public class JbLinkJobRequest
{
    public Guid? JobId { get; set; }
}

public class JbToggleRequest
{
    public bool On { get; set; }
}

public class JbPersonRequest
{
    public Guid PersonId { get; set; }
}

public class JbListRequest
{
    public Guid ListId { get; set; }
}

public sealed record JbJobOptionDto(Guid Id, string Code, string Title, JbClientDto Client, bool Linked);

public sealed record JbFinanceRowDto(string Task, decimal? Quoted, decimal Used);

public sealed record JbFinancialsDto(
    JbJobRefDto Job,
    IReadOnlyList<JbFinanceRowDto> Rows,
    string? QuoteNumber,
    string? PoNumber,
    string? InvoiceNumber);

public sealed record JbTemplateStepDto(Guid Id, string Text, int GapDays);

public sealed record JbTemplateDto(Guid Id, string Name, string? SavedBy, IReadOnlyList<JbTemplateStepDto> Steps);

public class JbTemplateStepWrite
{
    public string Text { get; set; } = "";
    public int GapDays { get; set; }
}

public class JbTemplateWriteRequest
{
    public string Name { get; set; } = "";
    public List<JbTemplateStepWrite> Steps { get; set; } = [];
}

public class JbSaveTemplateRequest
{
    public string Name { get; set; } = "";
}

public class JbApplyTemplateRequest
{
    public Guid TemplateId { get; set; }
    public DateOnly StartDate { get; set; }
}

public sealed record JbAdminListDto(Guid Id, string Name, Guid? PersonId, string? PersonName, int SortOrder, bool Archived, int Cards);

public class JbListWriteRequest
{
    public string Name { get; set; } = "";
    public Guid? PersonId { get; set; }
}

public class JbOrderRequest
{
    public List<Guid> Ids { get; set; } = [];
}

public sealed record JbLogRowDto(Guid Id, DateTime At, Guid? PersonId, string? PersonName, JbActivityKind Kind, string Text, Guid? CardId, string CardLabel, string? ClientColor);

public sealed record JbLogPageDto(IReadOnlyList<JbLogRowDto> Rows, string? Next);

public sealed record JbLogQuery(Guid? PersonId, JbActivityKind? Kind, DateOnly? From, DateOnly? To, string? Search, string? Cursor);

public sealed record JbBellItemDto(
    Guid Id,
    JbNotificationKind Kind,
    Guid CardId,
    string CardLabel,
    JbClientDto? Client,
    Guid? ActorId,
    string Text,
    Guid? CommentId,
    string? Quote,
    DateTime CreatedAt,
    bool Read);

public sealed record JbBellDto(int UnreadMentions, int UnreadAll, IReadOnlyList<JbBellItemDto> Items);

public sealed record JbNotifySettingDto(JbNotificationKind Kind, bool Bell, bool Email);

public class JbNotifySettingsRequest
{
    public List<JbNotifySettingDto> Settings { get; set; } = [];
}

public sealed record JbDueStepDto(Guid Id, string Text, DateOnly DueDate, Guid CardId, string? Code, string CardTitle, JbClientDto? Client);

public sealed record JbMeDto(
    IReadOnlyList<JbDueStepDto> Due,
    IReadOnlyList<JbTileDto> InMyList,
    IReadOnlyList<JbTileDto> MyStepsElsewhere,
    IReadOnlyList<JbTileDto> Following);

public sealed record JbCalendarItemDto(Guid StepId, string Text, DateOnly DueDate, bool Done, Guid? PersonId, Guid CardId, string? Code, JbClientDto? Client);

public sealed record JbFileDto(string Name, string Url, bool IsFolder, long Size, DateTime? LastModified);

public sealed record JbFolderDto(string Url, string Path, IReadOnlyList<JbFileDto> Items);
