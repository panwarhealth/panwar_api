using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Models.Enums;

namespace Panwar.Api.Services.Timesheets;

public interface ITsReportScheduleService
{
    Task<IReadOnlyList<TsReportScheduleDto>> ListAsync(TsViewer viewer, CancellationToken cancellationToken = default);
    Task<TsReportScheduleDto> CreateAsync(TsViewer viewer, TsReportScheduleWriteRequest data, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(TsViewer viewer, Guid scheduleId, CancellationToken cancellationToken = default);
}

public class TsReportScheduleService : ITsReportScheduleService
{
    private const int MaxName = 200;
    private const int MaxFilterValues = 500;

    private readonly AppDbContext _context;

    public TsReportScheduleService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<TsReportScheduleDto>> ListAsync(TsViewer viewer, CancellationToken cancellationToken = default)
        => (await _context.TsReportSchedules.AsNoTracking()
                .Where(s => s.PersonId == viewer.PersonId)
                .OrderBy(s => s.Name)
                .ToListAsync(cancellationToken))
            .Select(ToDto).ToList();

    public async Task<TsReportScheduleDto> CreateAsync(TsViewer viewer, TsReportScheduleWriteRequest data, CancellationToken cancellationToken = default)
    {
        var name = new string(data.Name.Where(c => !char.IsControl(c)).ToArray()).Trim();
        if (name.Length == 0 || name.Length > MaxName) throw new TsValidationException("Give the report a name");
        if (!Enum.TryParse<TsReportFrequency>(data.Frequency, true, out var frequency) || !Enum.IsDefined(frequency))
            throw new TsValidationException("Choose how often the report is sent");
        if (frequency == TsReportFrequency.FiveMinutes && !viewer.IsAdmin)
            throw new TsValidationException("Only timesheet admins can send a report every 5 minutes");
        if (!Enum.TryParse<TsReportFormat>(data.Format, true, out var format) || !Enum.IsDefined(format))
            throw new TsValidationException("Choose Excel or CSV");
        if (new[] { data.ClientIds.Count, data.JobIds.Count, data.TaskIds.Count, data.PersonIds.Count, data.Roles.Count }.Any(n => n > MaxFilterValues))
            throw new TsValidationException("That report has too many filters to schedule");

        var now = DateTime.UtcNow;
        var schedule = new TsReportSchedule
        {
            Id = Guid.NewGuid(),
            PersonId = viewer.PersonId,
            Name = name,
            ClientIds = data.ClientIds,
            JobIds = data.JobIds,
            TaskIds = data.TaskIds,
            PersonIds = data.PersonIds,
            Roles = data.Roles,
            OpenOnly = data.OpenOnly,
            Frequency = frequency,
            Format = format,
            NextSendAt = TsReportScheduleTimes.NextSend(frequency, now),
            CreatedAt = now
        };
        _context.TsReportSchedules.Add(schedule);
        await _context.SaveChangesAsync(cancellationToken);
        return ToDto(schedule);
    }

    public async Task<bool> DeleteAsync(TsViewer viewer, Guid scheduleId, CancellationToken cancellationToken = default)
        => await _context.TsReportSchedules
            .Where(s => s.Id == scheduleId && s.PersonId == viewer.PersonId)
            .ExecuteDeleteAsync(cancellationToken) > 0;

    private static TsReportScheduleDto ToDto(TsReportSchedule s) => new(
        s.Id, s.Name, s.Frequency.ToString().ToLowerInvariant(), s.Format.ToString().ToLowerInvariant(),
        s.NextSendAt, s.LastSentAt, s.ClientIds, s.JobIds, s.TaskIds, s.PersonIds, s.Roles, s.OpenOnly);
}
