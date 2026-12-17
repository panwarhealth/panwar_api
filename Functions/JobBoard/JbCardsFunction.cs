using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Services.JobBoard;
using Panwar.Api.Shared.Extensions;

namespace Panwar.Api.Functions.JobBoard;

public class JbCardsFunction
{
    private readonly IJbViewerService _viewers;
    private readonly IJbCardService _cards;

    public JbCardsFunction(IJbViewerService viewers, IJbCardService cards)
    {
        _viewers = viewers;
        _cards = cards;
    }

    [Function("JbGetCard")]
    public Task<HttpResponseData> Get(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/cards/{cardId:guid}")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) => await req.JsonOrNotFoundAsync(await _cards.GetAsync(viewer, cardId, ct)));

    [Function("JbCreateCard")]
    public Task<HttpResponseData> Create(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "jb/cards")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonAsync(await _cards.CreateAsync(viewer, await req.ReadJsonAsync<JbCardCreateRequest>(), ct), HttpStatusCode.Created));

    [Function("JbEditCard")]
    public Task<HttpResponseData> Edit(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/cards/{cardId:guid}")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonOrNotFoundAsync(await _cards.EditAsync(viewer, cardId, await req.ReadJsonAsync<JbCardEditRequest>(), ct)));

    [Function("JbMoveCard")]
    public Task<HttpResponseData> Move(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/cards/{cardId:guid}/position")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _cards.MoveAsync(viewer, cardId, await req.ReadJsonAsync<JbCardMoveRequest>(), ct)));

    [Function("JbArchiveCard")]
    public Task<HttpResponseData> Archive(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/cards/{cardId:guid}/archived")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _cards.SetArchivedAsync(viewer, cardId, (await req.ReadJsonAsync<JbArchiveRequest>()).Archived, ct)));

    [Function("JbDeleteCard")]
    public Task<HttpResponseData> Delete(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "jb/cards/{cardId:guid}")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _cards.DeleteAsync(viewer, cardId, ct)));

    [Function("JbDeletedCards")]
    public Task<HttpResponseData> Deleted(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/deleted-cards")] HttpRequestData req, FunctionContext context)
        => JbHttp.Admin(req, context, _viewers, async (_, ct) => await req.JsonAsync(new { cards = await _cards.DeletedAsync(ct) }));

    [Function("JbRestoreCard")]
    public Task<HttpResponseData> Restore(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/deleted-cards/{cardId:guid}/restore")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Admin(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _cards.RestoreAsync(viewer, cardId, ct)));

    [Function("JbCardTemplates")]
    public Task<HttpResponseData> CardTemplates(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/card-templates")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (_, ct) => await req.JsonAsync(new { templates = await _cards.CardTemplatesAsync(ct) }));

    [Function("JbSetCardTemplate")]
    public Task<HttpResponseData> SetCardTemplate(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/cards/{cardId:guid}/template")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Admin(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _cards.SetIsTemplateAsync(viewer, cardId, (await req.ReadJsonAsync<JbToggleRequest>()).On, ct)));

    [Function("JbMarkCardSeen")]
    public Task<HttpResponseData> Seen(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/cards/{cardId:guid}/seen")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _cards.MarkSeenAsync(viewer, cardId, ct)));
}
