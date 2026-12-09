namespace Panwar.Api.Models.DTOs;

public record XmasScoreDto(string Name, int Score);

public record XmasScoreWriteRequest(string? Name, int Score);

