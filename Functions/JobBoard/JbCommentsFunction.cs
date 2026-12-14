using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Services.JobBoard;
using Panwar.Api.Shared.Extensions;

namespace Panwar.Api.Functions.JobBoard;

public class JbCommentsFunction
{
    private readonly IJbViewerService _viewers;
    private readonly IJbCommentService _comments;

    public JbCommentsFunction(IJbViewerService viewers, IJbCommentService comments)
    {
        _viewers = viewers;
        _comments = comments;
    }

    [Function("JbCardFeed")]
    public Task<HttpResponseData> Feed(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/cards/{cardId:guid}/feed")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) => await req.JsonOrNotFoundAsync(await _comments.FeedAsync(viewer, cardId, ct)));

    [Function("JbAddComment")]
    public Task<HttpResponseData> Add(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "jb/cards/{cardId:guid}/comments")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonOrNotFoundAsync(await _comments.AddAsync(viewer, cardId, await req.ReadJsonAsync<JbCommentWriteRequest>(), ct), HttpStatusCode.Created));

    [Function("JbEditComment")]
    public Task<HttpResponseData> Edit(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/comments/{commentId:guid}")] HttpRequestData req, FunctionContext context, Guid commentId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonOrNotFoundAsync(await _comments.EditAsync(viewer, commentId, await req.ReadJsonAsync<JbCommentWriteRequest>(), ct)));

    [Function("JbDeleteComment")]
    public Task<HttpResponseData> Delete(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "jb/comments/{commentId:guid}")] HttpRequestData req, FunctionContext context, Guid commentId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _comments.DeleteAsync(viewer, commentId, ct)));

    [Function("JbReactToComment")]
    public Task<HttpResponseData> React(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/comments/{commentId:guid}/reaction")] HttpRequestData req, FunctionContext context, Guid commentId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonOrNotFoundAsync(await _comments.ReactAsync(viewer, commentId, (await req.ReadJsonAsync<JbReactRequest>()).Emoji, ct)));
}
