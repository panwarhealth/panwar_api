using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;

namespace Panwar.Api.Services.Timesheets;

public interface ITsClientService
{
    Task<IReadOnlyList<TsClientDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<TsClientDto> CreateAsync(TsClientWriteRequest data, CancellationToken cancellationToken = default);
    Task<TsClientDto?> UpdateAsync(Guid clientId, TsClientWriteRequest data, CancellationToken cancellationToken = default);
}

public class TsClientService : ITsClientService
{
    private const int MaxName = 200;
    private const int MaxPrefix = 10;
    private const int MaxLogoUrl = 500;
    private static readonly Regex HexColor = new("^#[0-9a-fA-F]{6}$");

    private readonly AppDbContext _context;

    public TsClientService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<TsClientDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var clients = await _context.TsClients.AsNoTracking()
            .Where(c => !c.Archived)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
        var codes = await AllCodesAsync(cancellationToken);
        return clients.Select(c => ToDto(c, codes)).ToList();
    }

    public async Task<TsClientDto> CreateAsync(TsClientWriteRequest data, CancellationToken cancellationToken = default)
    {
        var client = new TsClient { Id = Guid.NewGuid(), Name = "", CreatedAt = DateTime.UtcNow };
        await ApplyAsync(client, data, cancellationToken);
        _context.TsClients.Add(client);
        await _context.SaveChangesAsync(cancellationToken);
        return ToDto(client, await AllCodesAsync(cancellationToken));
    }

    public async Task<TsClientDto?> UpdateAsync(Guid clientId, TsClientWriteRequest data, CancellationToken cancellationToken = default)
    {
        var client = await _context.TsClients.FirstOrDefaultAsync(c => c.Id == clientId, cancellationToken);
        if (client is null) return null;
        await ApplyAsync(client, data, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return ToDto(client, await AllCodesAsync(cancellationToken));
    }

    private async Task<List<string>> AllCodesAsync(CancellationToken cancellationToken)
        => await _context.TsJobs.AsNoTracking().Select(j => j.Code).ToListAsync(cancellationToken);

    private async Task ApplyAsync(TsClient client, TsClientWriteRequest data, CancellationToken cancellationToken)
    {
        var name = data.Name.Trim();
        var prefix = data.SuppliesOwnCodes ? null : data.CodePrefix?.Trim().ToUpperInvariant();
        if (name.Length == 0 || name.Length > MaxName) throw new TsValidationException("Client name is required");
        if (!data.SuppliesOwnCodes && (string.IsNullOrEmpty(prefix) || prefix.Length > MaxPrefix || !prefix.All(char.IsLetter)))
            throw new TsValidationException("Job code prefix must be letters only, like RB");
        if (await _context.TsClients.AnyAsync(c => c.Id != client.Id && c.Name.ToLower() == name.ToLower(), cancellationToken))
            throw new TsValidationException($"{name} already exists");
        var color = string.IsNullOrWhiteSpace(data.Color) ? null : data.Color.Trim().ToLowerInvariant();
        if (color is not null && !HexColor.IsMatch(color)) throw new TsValidationException("Colour must be a hex value like #702f8f");
        var logo = string.IsNullOrWhiteSpace(data.LogoUrl) ? null : data.LogoUrl.Trim();
        if (logo is not null && (logo.Length > MaxLogoUrl || !Uri.TryCreate(logo, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps))
            throw new TsValidationException("Logo must be a full https:// image link");

        client.Name = name;
        client.CodePrefix = prefix;
        client.SuppliesOwnCodes = data.SuppliesOwnCodes;
        client.Color = color;
        client.LogoUrl = logo;
        client.UpdatedAt = DateTime.UtcNow;
    }

    private static TsClientDto ToDto(TsClient client, IReadOnlyCollection<string> codes)
        => new(client.Id, client.Name, client.CodePrefix, client.SuppliesOwnCodes,
            client.SuppliesOwnCodes || string.IsNullOrEmpty(client.CodePrefix) ? null : TsJobCodes.Next(client.CodePrefix, codes),
            client.Color, client.LogoUrl);
}
