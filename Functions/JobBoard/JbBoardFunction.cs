using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Panwar.Api.Models.Enums;
using Panwar.Api.Services.JobBoard;
using Panwar.Api.Shared.Extensions;

namespace Panwar.Api.Functions.JobBoard;

public class JbBoardFunction
{
    private readonly IJbViewerService _viewers;
    private readonly IJbBoardService _board;

    public JbBoardFunction(IJbViewerService viewers, IJbBoardService board)
    {
        _viewers = viewers;
        _board = board;
    }

    [Function("JbGetBoard")]
    public Task<HttpResponseData> Get(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/board")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) => await req.JsonAsync(await _board.GetAsync(viewer, ct)));

    [Function("JbSearch")]
    public Task<HttpResponseData> Search(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/search")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonAsync(new { cards = await _board.SearchAsync(viewer, req.Query["q"] ?? "", ct) }));

    [Function("JbSetLook")]
    public Task<HttpResponseData> SetLook(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/me/look")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
        {
            var body = await req.ReadJsonAsync<LookRequest>();
            await _board.SetLookAsync(viewer, body.Look, ct);
            return req.CreateResponse(HttpStatusCode.NoContent);
        });

    private sealed class LookRequest
    {
        public JbLook Look { get; set; }
    }
}
