using System.Globalization;
using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.Enums;

namespace Panwar.Api.Services.Timesheets;

public interface ITsReportScheduleSender
{
    Task SendDueAsync(CancellationToken cancellationToken = default);
}

public class TsReportScheduleSender : ITsReportScheduleSender
{
    private const string XlsxType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    private static readonly TimeSpan RetryWindow = TimeSpan.FromDays(1);

    private readonly AppDbContext _context;
    private readonly ITsReportService _reports;
    private readonly ITsReportExporter _exporter;
    private readonly IEmployeeRoleService _roles;
    private readonly IEmailService _email;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TsReportScheduleSender> _logger;

    public TsReportScheduleSender(AppDbContext context, ITsReportService reports, ITsReportExporter exporter,
        IEmployeeRoleService roles, IEmailService email, IConfiguration configuration, ILogger<TsReportScheduleSender> logger)
    {
        _context = context;
        _reports = reports;
        _exporter = exporter;
        _roles = roles;
        _email = email;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendDueAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var due = await _context.TsReportSchedules.Include(s => s.Person)
            .Where(s => s.NextSendAt <= now)
            .OrderBy(s => s.NextSendAt)
            .ToListAsync(cancellationToken);

        foreach (var schedule in due)
        {
            try
            {
                if (await SendAsync(schedule, now, cancellationToken)) schedule.LastSentAt = now;
                schedule.NextSendAt = TsReportScheduleTimes.NextSend(schedule.Frequency, now);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Scheduled report {ScheduleId} failed to send", schedule.Id);
                if (now - schedule.NextSendAt > RetryWindow)
                    schedule.NextSendAt = TsReportScheduleTimes.NextSend(schedule.Frequency, now);
            }
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task<bool> SendAsync(TsReportSchedule schedule, DateTime now, CancellationToken cancellationToken)
    {
        var person = schedule.Person;
        if (person.Archived || string.IsNullOrEmpty(person.Email))
        {
            _logger.LogWarning("Scheduled report {ScheduleId} skipped: its owner is archived or has no email", schedule.Id);
            return false;
        }

        var entraId = await _context.Users.AsNoTracking()
            .Where(u => u.Type == UserType.Employee && u.Email.ToLower() == person.Email)
            .Select(u => u.EntraId)
            .FirstOrDefaultAsync(cancellationToken);
        var roles = entraId is null ? [] : await _roles.GetRolesAsync(entraId, cancellationToken);
        if (roles.Length == 0)
        {
            _logger.LogWarning("Scheduled report {ScheduleId} skipped: its owner has no staff portal roles", schedule.Id);
            return false;
        }

        var viewer = new TsViewer(person.Id, TsNames.Full(person), TsRoles.LevelFor(roles));
        var (from, to) = TsReportScheduleTimes.PeriodBefore(schedule.Frequency, now);
        var filter = new TsReportFilter(from, to, schedule.ClientIds, schedule.JobIds, schedule.TaskIds, schedule.PersonIds, schedule.Roles, schedule.OpenOnly);
        var rows = await _reports.DetailedRowsAsync(viewer, filter, cancellationToken);

        var csv = schedule.Format == TsReportFormat.Csv;
        var attachment = new EmailAttachment(
            $"time_report_from{from:yyyy-MM-dd}to{to:yyyy-MM-dd}.{(csv ? "csv" : "xlsx")}",
            csv ? "text/csv; charset=utf-8" : XlsxType,
            csv ? _exporter.ToCsv(rows) : _exporter.ToXlsx(rows));

        await _email.SendHtmlEmailAsync(person.Email, $"Time report: {schedule.Name}", Body(schedule.Name, from, to, rows), attachment, cancellationToken);
        return true;
    }

    private string Body(string name, DateOnly from, DateOnly to, IReadOnlyList<TsDetailedRow> rows)
    {
        string Day(DateOnly d) => d.ToString("d MMMM yyyy", CultureInfo.InvariantCulture);
        var url = $"{_configuration["EMPLOYEE_PORTAL_URL"]}/app/timesheets/reports";
        var summary = rows.Count == 0
            ? "No time was recorded for this report in that period, so the attached file has no entries."
            : $"The attached file has {rows.Count} {(rows.Count == 1 ? "entry" : "entries")} totalling {rows.Sum(r => r.Hours).ToString("0.00", CultureInfo.InvariantCulture)} hours.";
        return $@"<div style=""font-family:Arial,sans-serif;font-size:15px;line-height:1.5;color:#2b2c2c"">
<p>Your scheduled time report <b>{WebUtility.HtmlEncode(name)}</b> for {Day(from)} to {Day(to)} is attached.</p>
<p>{summary}</p>
<p>This email is sent automatically. To change or stop it, open <a href=""{url}"">Reports</a> in the staff portal and select Scheduled emails.</p>
</div>";
    }
}
