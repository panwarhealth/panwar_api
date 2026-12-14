using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Panwar.Api.Functions.Timesheets;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Models.Enums;
using Panwar.Api.Services.JobBoard;
using Panwar.Api.Shared.Extensions;

namespace Panwar.Api.Functions.JobBoard;

public class JbAdminFunction
{
    private readonly IJbViewerService _viewers;
    private readonly IJbListService _lists;
    private readonly IJbActivityQueryService _activity;

    public JbAdminFunction(IJbViewerService viewers, IJbListService lists, IJbActivityQueryService activity)
    {
        _viewers = viewers;
        _lists = lists;
        _activity = activity;
    }

    [Function("JbAdminLists")]
    public Task<HttpResponseData> Lists(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/admin/lists")] HttpRequestData req, FunctionContext context)
        => JbHttp.Admin(req, context, _viewers, async (_, ct) => await req.JsonAsync(new { lists = await _lists.ListAsync(ct) }));

    [Function("JbCreateList")]
    public Task<HttpResponseData> CreateList(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "jb/admin/lists")] HttpRequestData req, FunctionContext context)
        => JbHttp.Admin(req, context, _viewers, async (_, ct) =>
            await req.JsonAsync(await _lists.CreateAsync(await req.ReadJsonAsync<JbListWriteRequest>(), ct), HttpStatusCode.Created));

    [Function("JbReorderLists")]
    public Task<HttpResponseData> ReorderLists(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/admin/lists/order")] HttpRequestData req, FunctionContext context)
        => JbHttp.Admin(req, context, _viewers, async (_, ct) =>
        {
            await _lists.ReorderAsync((await req.ReadJsonAsync<JbOrderRequest>()).Ids, ct);
            return req.CreateResponse(HttpStatusCode.NoContent);
        });

    [Function("JbUpdateList")]
    public Task<HttpResponseData> UpdateList(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/admin/lists/{listId:guid}")] HttpRequestData req, FunctionContext context, Guid listId)
        => JbHttp.Admin(req, context, _viewers, async (_, ct) =>
            await req.JsonOrNotFoundAsync(await _lists.UpdateAsync(listId, await req.ReadJsonAsync<JbListWriteRequest>(), ct)));

    [Function("JbArchiveList")]
    public Task<HttpResponseData> ArchiveList(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/admin/lists/{listId:guid}/archived")] HttpRequestData req, FunctionContext context, Guid listId)
        => JbHttp.Admin(req, context, _viewers, async (_, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _lists.SetArchivedAsync(listId, (await req.ReadJsonAsync<JbArchiveRequest>()).Archived, ct)));

    [Function("JbActivityLog")]
    public Task<HttpResponseData> Activity(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/admin/activity")] HttpRequestData req, FunctionContext context)
        => JbHttp.Admin(req, context, _viewers, async (_, ct) =>
        {
            var kind = req.Query["kind"];
            var query = new JbLogQuery(
                TsHttp.Id(req, "person"),
                string.IsNullOrEmpty(kind) ? null : TsHttp.Enum(req, "kind", JbActivityKind.Created),
                TsHttp.Date(req, "from"),
                TsHttp.Date(req, "to"),
                req.Query["q"],
                req.Query["cursor"]);
            return await req.JsonAsync(await _activity.PageAsync(query, ct));
        });
}
