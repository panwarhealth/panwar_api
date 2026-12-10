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
    IReadOnlyList<Guid> MirrorListIds);

public sealed record JbListDto(Guid Id, string Name, Guid? PersonId, int SortOrder);

public sealed record JbBoardDto(
    Guid MeId,
    bool IsAdmin,
    JbLook Look,
    IReadOnlyList<JbListDto> Lists,
    IReadOnlyList<JbTileDto> Cards,
    IReadOnlyList<JbPersonDto> People);

public sealed record JbStepDto(Guid Id, string Text, Guid? PersonId, DateOnly? DueDate, DateTime? DoneAt, int SortOrder);

public sealed record JbLinkDto(Guid Id, string Title, string Url);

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
}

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
