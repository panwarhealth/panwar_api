using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Services.Timesheets;

namespace Panwar.Api.Services.JobBoard;

public interface IJbActivityQueryService
{
    Task<JbLogPageDto> PageAsync(JbLogQuery query, CancellationToken cancellationToken = default);
}

public class JbActivityQueryService : IJbActivityQueryService
{
    private const int PageSize = 50;
    private static readonly TimeZoneInfo Sydney = TimeZoneInfo.FindSystemTimeZoneById("Australia/Sydney");

    private readonly AppDbContext _context;

    public JbActivityQueryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<JbLogPageDto> PageAsync(JbLogQuery query, CancellationToken cancellationToken = default)
    {
        var rows = _context.JbActivities.AsNoTracking();
        if (query.PersonId is { } personId) rows = rows.Where(a => a.PersonId == personId);
        if (query.Kind is { } kind) rows = rows.Where(a => a.Kind == kind);
        if (query.From is { } from) rows = rows.Where(a => a.At >= StartOfDayUtc(from));
        if (query.To is { } to) rows = rows.Where(a => a.At < StartOfDayUtc(to.AddDays(1)));
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var text = query.Search.Trim().ToLower();
            rows = rows.Where(a => a.CardLabel.ToLower().Contains(text) || a.Text.ToLower().Contains(text));
        }
        if (query.Cursor is not null)
        {
            var (at, id) = ParseCursor(query.Cursor);
            rows = rows.Where(a => a.At < at || (a.At == at && a.Id.CompareTo(id) < 0));
        }

        var page = await rows
            .OrderByDescending(a => a.At).ThenByDescending(a => a.Id)
            .Take(PageSize + 1)
            .Select(a => new JbLogRowDto(a.Id, a.At, a.PersonId,
                a.Person == null ? null : (a.Person.FirstName + " " + a.Person.LastName).Trim(),
                a.Kind, a.Text, a.CardId, a.CardLabel,
                a.Card == null ? null : a.Card.Job != null ? a.Card.Job.Client.Color : a.Card.Client != null ? a.Card.Client.Color : null))
            .ToListAsync(cancellationToken);

        var more = page.Count > PageSize;
        if (more) page.RemoveAt(PageSize);
        return new JbLogPageDto(page, more ? $"{page[^1].At.Ticks}_{page[^1].Id}" : null);
    }

    private static DateTime StartOfDayUtc(DateOnly date)
        => TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(TimeOnly.MinValue), Sydney);

    private static (DateTime, Guid) ParseCursor(string cursor)
    {
        var parts = cursor.Split('_');
        if (parts.Length != 2 || !long.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var ticks) || !Guid.TryParse(parts[1], out var id))
            throw new TsValidationException("That page link isn't valid");
        return (new DateTime(ticks, DateTimeKind.Utc), id);
    }
}
