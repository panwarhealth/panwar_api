using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;

namespace Panwar.Api.Services.Timesheets;

public interface ITsHolidayService
{
    Task<IReadOnlyList<TsHolidayDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<TsHolidayDto> CreateAsync(TsHolidayWriteRequest data, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid holidayId, CancellationToken cancellationToken = default);
}

public class TsHolidayService : ITsHolidayService
{
    private const int MaxName = 100;

    private readonly AppDbContext _context;

    public TsHolidayService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<TsHolidayDto>> ListAsync(CancellationToken cancellationToken = default)
        => await _context.TsPublicHolidays.AsNoTracking()
            .OrderBy(h => h.Date).ThenBy(h => h.State)
            .Select(h => new TsHolidayDto(h.Id, h.Date, h.State, h.Name))
            .ToListAsync(cancellationToken);

    public async Task<TsHolidayDto> CreateAsync(TsHolidayWriteRequest data, CancellationToken cancellationToken = default)
    {
        var name = data.Name.Trim();
        if (name.Length == 0 || name.Length > MaxName) throw new TsValidationException("Holiday name is required");
        if (!TsStates.IsValid(data.State)) throw new TsValidationException("Pick NSW or VIC");
        if (await _context.TsPublicHolidays.AnyAsync(h => h.State == data.State && h.Date == data.Date, cancellationToken))
            throw new TsValidationException($"{data.State} already has a holiday on that day");

        var holiday = new TsPublicHoliday { Id = Guid.NewGuid(), Date = data.Date, State = data.State, Name = name };
        _context.TsPublicHolidays.Add(holiday);
        await _context.SaveChangesAsync(cancellationToken);
        return new TsHolidayDto(holiday.Id, holiday.Date, holiday.State, holiday.Name);
    }

    public async Task<bool> DeleteAsync(Guid holidayId, CancellationToken cancellationToken = default)
        => await _context.TsPublicHolidays.Where(h => h.Id == holidayId).ExecuteDeleteAsync(cancellationToken) > 0;
}

public static class TsStates
{
    public static readonly string[] All = ["NSW", "VIC"];

    public static bool IsValid(string? state) => state is not null && All.Contains(state);
}
