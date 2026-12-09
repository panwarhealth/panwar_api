using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;

namespace Panwar.Api.Services;

public partial class XmasScoreService : IXmasScoreService
{
    private const int BoardSize = 10;
    private const int MaxScore = 10_000_000;

    private static readonly HashSet<string> Blocked =
    [
        "ASS", "CUM", "CNT", "COC", "COK", "DIC", "DIK", "DIX", "FAG", "FCK", "FKU", "FUC", "FUK", "FUX",
        "JIZ", "KKK", "KNT", "KYS", "NGR", "NIG", "PIS", "POO", "SEX", "SHT", "SUK", "TIT", "TWT", "VAG", "WTF",
    ];

    private readonly AppDbContext _context;

    public XmasScoreService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<XmasScoreDto>> TopAsync(CancellationToken cancellationToken = default)
        => await _context.XmasScores
            .OrderByDescending(s => s.Score)
            .ThenBy(s => s.CreatedAt)
            .Take(BoardSize)
            .Select(s => new XmasScoreDto(s.Name, s.Score))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<XmasScoreDto>> SubmitAsync(XmasScoreWriteRequest data, CancellationToken cancellationToken = default)
    {
        var name = data.Name?.Trim().ToUpperInvariant() ?? "";
        if (!Initials().IsMatch(name))
            throw new XmasScoreValidationException("Initials must be three letters.");
        if (Blocked.Contains(name))
            throw new XmasScoreValidationException("Please choose different initials.");
        if (data.Score <= 0 || data.Score > MaxScore)
            throw new XmasScoreValidationException("That score cannot be saved.");

        _context.XmasScores.Add(new XmasScore { Name = name, Score = data.Score, CreatedAt = DateTime.UtcNow });
        await _context.SaveChangesAsync(cancellationToken);
        return await TopAsync(cancellationToken);
    }

    [GeneratedRegex("^[A-Z]{3}$")]
    private static partial Regex Initials();
}
