using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using Panwar.Api.Functions.Timesheets;
using Panwar.Api.Services.JobBoard;
using Panwar.Api.Shared.Extensions;

namespace Panwar.Api.Functions.JobBoard;

public class JbViewsFunction
{
    private readonly IJbViewerService _viewers;
    private readonly IJbMeService _me;
    private readonly IJbCalendarService _calendar;
    private readonly IJbExportService _export;
    private readonly IConfiguration _configuration;

    public JbViewsFunction(IJbViewerService viewers, IJbMeService me, IJbCalendarService calendar, IJbExportService export, IConfiguration configuration)
    {
        _viewers = viewers;
        _me = me;
        _calendar = calendar;
        _export = export;
        _configuration = configuration;
    }

    [Function("JbMe")]
    public Task<HttpResponseData> Me(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/me")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) => await req.JsonAsync(await _me.GetAsync(viewer, ct)));

    [Function("JbCalendar")]
    public Task<HttpResponseData> Calendar(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/calendar")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonAsync(new
            {
                steps = await _calendar.RangeAsync(viewer, TsHttp.RequiredDate(req, "from"), TsHttp.RequiredDate(req, "to"), TsHttp.Ids(req, "people"), ct)
            }));

    [Function("JbCalendarFeedLink")]
    public Task<HttpResponseData> FeedLink(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/me/calendar-feed")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonAsync(new { url = $"{req.ApiBase(_configuration)}/api/jb/calendar/{await _calendar.FeedTokenAsync(viewer, ct)}.ics" }));

    [Function("JbCalendarFeed")]
    public async Task<HttpResponseData> Feed(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/calendar/{token}")] HttpRequestData req, string token)
    {
        var ics = await _calendar.IcsAsync(Path.GetFileNameWithoutExtension(token));
        if (ics is null) return req.CreateResponse(HttpStatusCode.NotFound);
        var resp = req.CreateResponse(HttpStatusCode.OK);
        resp.Headers.Add("Content-Type", "text/calendar; charset=utf-8");
        await resp.WriteStringAsync(ics);
        return resp;
    }

    [Function("JbExportCsv")]
    public Task<HttpResponseData> ExportCsv(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/admin/export.csv")] HttpRequestData req, FunctionContext context)
        => JbHttp.Admin(req, context, _viewers, async (_, ct) =>
            await TsHttp.File(req, await _export.CsvAsync(ct), "text/csv; charset=utf-8", $"job-board-{DateTime.UtcNow:yyyy-MM-dd}.csv"));

    [Function("JbExportJson")]
    public Task<HttpResponseData> ExportJson(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/admin/export.json")] HttpRequestData req, FunctionContext context)
        => JbHttp.Admin(req, context, _viewers, async (_, ct) =>
            await TsHttp.File(req, await _export.JsonAsync(ct), "application/json", $"job-board-{DateTime.UtcNow:yyyy-MM-dd}.json"));
}
