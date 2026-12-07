using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Models.Enums;
using Panwar.Api.Services.Timesheets;

namespace Panwar.Api.Functions.Timesheets;

public class TsReportsFunction
{
    private const string XlsxType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    private readonly ITsViewerService _viewers;
    private readonly ITsReportService _reports;
    private readonly ITsReportExporter _exporter;
    private readonly ITsActivityService _activity;
    private readonly ITsSavedReportService _saved;
    private readonly ITsReportScheduleService _schedules;

    public TsReportsFunction(ITsViewerService viewers, ITsReportService reports, ITsReportExporter exporter, ITsSavedReportService saved, ITsActivityService activity, ITsReportScheduleService schedules)
    {
        _schedules = schedules;
        _activity = activity;
        _viewers = viewers;
        _reports = reports;
        _exporter = exporter;
        _saved = saved;
    }

    [Function("TsReportSummary")]
    public Task<HttpResponseData> Summary(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "ts/reports/summary")] HttpRequestData req, FunctionContext context)
        => TsHttp.Handle(req, context, _viewers, TsLevel.Member, async (viewer, ct) =>
            await TsHttp.Ok(req, await _reports.SummaryAsync(viewer, Filter(req), TsHttp.Enum(req, "groupBy", TsGroupBy.Client), ct)));

    [Function("TsReportDetailed")]
    public Task<HttpResponseData> Detailed(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "ts/reports/detailed")] HttpRequestData req, FunctionContext context)
        => TsHttp.Handle(req, context, _viewers, TsLevel.Member, async (viewer, ct) =>
            await TsHttp.Ok(req, await _reports.DetailedAsync(viewer, Filter(req), TsHttp.Enum(req, "groupBy", TsDetailedGroupBy.Date), ct)));

    [Function("TsActivityLog")]
    public Task<HttpResponseData> Activity(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "ts/reports/activity")] HttpRequestData req, FunctionContext context)
        => TsHttp.Handle(req, context, _viewers, TsLevel.Member, async (viewer, ct) =>
        {
            var kinds = (req.Query["kinds"] ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(k => Enum.TryParse<TsActivityKind>(k, true, out var kind) ? kind : throw new TsValidationException("kinds isn't valid"))
                .ToList();
            var filter = new TsActivityFilter(
                TsHttp.Date(req, "from"), TsHttp.Date(req, "to"),
                TsHttp.Ids(req, "clientIds"), TsHttp.Ids(req, "jobIds"), TsHttp.Ids(req, "taskIds"),
                TsHttp.Ids(req, "personIds"), TsHttp.Ids(req, "performedByIds"), kinds);
            return await TsHttp.Ok(req, await _activity.ListAsync(viewer, filter, ct));
        });

    [Function("TsReportOptions")]
    public Task<HttpResponseData> Options(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "ts/reports/options")] HttpRequestData req, FunctionContext context)
        => TsHttp.Handle(req, context, _viewers, TsLevel.Member, async (viewer, ct) =>
            await TsHttp.Ok(req, await _reports.OptionsAsync(viewer, ct)));

    [Function("TsReportExport")]
    public Task<HttpResponseData> Export(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "ts/reports/export.{format:regex(^(csv|xlsx)$)}")] HttpRequestData req, FunctionContext context, string format)
        => TsHttp.Handle(req, context, _viewers, TsLevel.Member, async (viewer, ct) =>
        {
            var filter = Filter(req);
            var rows = await _reports.DetailedRowsAsync(viewer, filter, ct);
            var name = $"time_report_from{filter.From:yyyy-MM-dd}to{filter.To:yyyy-MM-dd}.{format}";
            return format == "csv"
                ? await TsHttp.File(req, _exporter.ToCsv(rows), "text/csv; charset=utf-8", name)
                : await TsHttp.File(req, _exporter.ToXlsx(rows), XlsxType, name);
        });

    [Function("TsListSavedReports")]
    public Task<HttpResponseData> ListSaved(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "ts/saved-reports")] HttpRequestData req, FunctionContext context)
        => TsHttp.Handle(req, context, _viewers, TsLevel.Member, async (viewer, ct) =>
            await TsHttp.Ok(req, new { reports = await _saved.ListAsync(viewer, ct) }));

    [Function("TsCreateSavedReport")]
    public Task<HttpResponseData> CreateSaved(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "ts/saved-reports")] HttpRequestData req, FunctionContext context)
        => TsHttp.Handle(req, context, _viewers, TsLevel.Member, async (viewer, ct) =>
            await TsHttp.Ok(req, await _saved.CreateAsync(viewer, await TsHttp.Body<TsSavedReportWriteRequest>(req), ct), HttpStatusCode.Created));

    [Function("TsDeleteSavedReport")]
    public Task<HttpResponseData> DeleteSaved(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "ts/saved-reports/{reportId:guid}")] HttpRequestData req, FunctionContext context, Guid reportId)
        => TsHttp.Handle(req, context, _viewers, TsLevel.Member, async (viewer, ct) =>
            await TsHttp.NoContentOrNotFound(req, await _saved.DeleteAsync(viewer, reportId, ct)));

    [Function("TsListReportSchedules")]
    public Task<HttpResponseData> ListSchedules(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "ts/report-schedules")] HttpRequestData req, FunctionContext context)
        => TsHttp.Handle(req, context, _viewers, TsLevel.Member, async (viewer, ct) =>
            await TsHttp.Ok(req, new { schedules = await _schedules.ListAsync(viewer, ct) }));

    [Function("TsCreateReportSchedule")]
    public Task<HttpResponseData> CreateSchedule(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "ts/report-schedules")] HttpRequestData req, FunctionContext context)
        => TsHttp.Handle(req, context, _viewers, TsLevel.Member, async (viewer, ct) =>
            await TsHttp.Ok(req, await _schedules.CreateAsync(viewer, await TsHttp.Body<TsReportScheduleWriteRequest>(req), ct), HttpStatusCode.Created));

    [Function("TsDeleteReportSchedule")]
    public Task<HttpResponseData> DeleteSchedule(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "ts/report-schedules/{scheduleId:guid}")] HttpRequestData req, FunctionContext context, Guid scheduleId)
        => TsHttp.Handle(req, context, _viewers, TsLevel.Member, async (viewer, ct) =>
            await TsHttp.NoContentOrNotFound(req, await _schedules.DeleteAsync(viewer, scheduleId, ct)));

    private static TsReportFilter Filter(HttpRequestData req) => new(
        TsHttp.Date(req, "from"),
        TsHttp.Date(req, "to"),
        TsHttp.Ids(req, "clientIds"),
        TsHttp.Ids(req, "jobIds"),
        TsHttp.Ids(req, "taskIds"),
        TsHttp.Ids(req, "personIds"),
        (req.Query["roles"] ?? "").Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
        TsHttp.Flag(req, "openOnly"));
}
