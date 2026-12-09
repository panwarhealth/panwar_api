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
        "ANL", "ARS", "ASS", "AZZ", "BBW", "BCH", "BJS", "BUM", "CNT", "COC", "COK", "CUM", "CUN", "DCK",
        "DIC", "DIK", "DIX", "DKS", "DMN", "FAG", "FAP", "FCK", "FFS", "FKN", "FKU", "FKY", "FML", "FUC",
        "FUK", "FUQ", "FUX", "GAY", "GTF", "HOE", "JAP", "JIZ", "JZZ", "KKK", "KMS", "KNT", "KUM", "KYS",
        "LSD", "NAZ", "NGA", "NGR", "NIG", "NOB", "PCP", "PEE", "PIS", "PNS", "POO", "PRK", "PSS", "RPE",
        "SEX", "SHT", "SLT", "SOB", "STD", "SUC", "SUK", "SXX", "SXY", "THC", "TIT", "TTS", "TWT", "VAG",
        "WAP", "WNK", "WOP", "WTF", "XXX",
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
