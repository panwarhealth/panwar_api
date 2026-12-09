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
