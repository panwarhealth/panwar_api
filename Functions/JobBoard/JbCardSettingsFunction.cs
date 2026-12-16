using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Services.JobBoard;
using Panwar.Api.Shared.Extensions;

namespace Panwar.Api.Functions.JobBoard;

public class JbCardSettingsFunction
{
    private readonly IJbViewerService _viewers;
    private readonly IJbCardSettingsService _settings;
    private readonly IJbTagService _tags;
    private readonly IJbSharePointService _sharePoint;

    public JbCardSettingsFunction(IJbViewerService viewers, IJbCardSettingsService settings, IJbTagService tags, IJbSharePointService sharePoint)
    {
        _sharePoint = sharePoint;
        _viewers = viewers;
        _settings = settings;
        _tags = tags;
    }

    [Function("JbFindJobs")]
    public Task<HttpResponseData> FindJobs(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/jobs")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (_, ct) =>
            await req.JsonAsync(new { jobs = await _settings.FindJobsAsync(req.Query["q"] ?? "", ct) }));

    [Function("JbListClients")]
    public Task<HttpResponseData> ListClients(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/clients")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (_, ct) => await req.JsonAsync(new { clients = await _settings.ClientsAsync(ct) }));

    [Function("JbLinkJob")]
    public Task<HttpResponseData> LinkJob(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/cards/{cardId:guid}/job")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _settings.LinkJobAsync(viewer, cardId, (await req.ReadJsonAsync<JbLinkJobRequest>()).JobId, ct)));

    [Function("JbShowOnSchedule")]
    public Task<HttpResponseData> ShowOnSchedule(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/cards/{cardId:guid}/schedule")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _settings.SetShowOnScheduleAsync(viewer, cardId, (await req.ReadJsonAsync<JbToggleRequest>()).On, ct)));

    [Function("JbSetPrivate")]
    public Task<HttpResponseData> SetPrivate(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/cards/{cardId:guid}/private")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _settings.SetPrivateAsync(viewer, cardId, (await req.ReadJsonAsync<JbToggleRequest>()).On, ct)));

    [Function("JbAddAccess")]
    public Task<HttpResponseData> AddAccess(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "jb/cards/{cardId:guid}/access")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _settings.SetAccessAsync(viewer, cardId, (await req.ReadJsonAsync<JbPersonRequest>()).PersonId, true, ct)));

    [Function("JbRemoveAccess")]
    public Task<HttpResponseData> RemoveAccess(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "jb/cards/{cardId:guid}/access/{personId:guid}")] HttpRequestData req, FunctionContext context, Guid cardId, Guid personId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _settings.SetAccessAsync(viewer, cardId, personId, false, ct)));

    [Function("JbAddFollower")]
    public Task<HttpResponseData> AddFollower(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "jb/cards/{cardId:guid}/followers")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _settings.SetFollowerAsync(viewer, cardId, (await req.ReadJsonAsync<JbPersonRequest>()).PersonId, true, ct)));

    [Function("JbRemoveFollower")]
    public Task<HttpResponseData> RemoveFollower(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "jb/cards/{cardId:guid}/followers/{personId:guid}")] HttpRequestData req, FunctionContext context, Guid cardId, Guid personId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _settings.SetFollowerAsync(viewer, cardId, personId, false, ct)));

    [Function("JbAddMirror")]
    public Task<HttpResponseData> AddMirror(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "jb/cards/{cardId:guid}/mirrors")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _settings.SetMirrorAsync(viewer, cardId, (await req.ReadJsonAsync<JbListRequest>()).ListId, true, ct)));

    [Function("JbRemoveMirror")]
    public Task<HttpResponseData> RemoveMirror(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "jb/cards/{cardId:guid}/mirrors/{listId:guid}")] HttpRequestData req, FunctionContext context, Guid cardId, Guid listId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _settings.SetMirrorAsync(viewer, cardId, listId, false, ct)));

    [Function("JbAddLink")]
    public Task<HttpResponseData> AddLink(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "jb/cards/{cardId:guid}/links")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _settings.AddLinkAsync(viewer, cardId, await req.ReadJsonAsync<JbLinkWrite>(), ct)));

    [Function("JbRemoveLink")]
    public Task<HttpResponseData> RemoveLink(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "jb/cards/{cardId:guid}/links/{linkId:guid}")] HttpRequestData req, FunctionContext context, Guid cardId, Guid linkId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await JbHttp.NoContentOrNotFound(req, await _settings.RemoveLinkAsync(viewer, cardId, linkId, ct)));

    [Function("JbLinkFile")]
    public Task<HttpResponseData> LinkFile(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/cards/{cardId:guid}/links/{linkId:guid}/file")] HttpRequestData req, FunctionContext context, Guid cardId, Guid linkId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
        {
            if (await _settings.FileUrlAsync(viewer, cardId, linkId, ct) is not { } url) return req.CreateResponse(HttpStatusCode.NotFound);
            var response = req.CreateResponse(HttpStatusCode.Redirect);
            response.Headers.Add("Location", url);
            return response;
        });

    [Function("JbFinancials")]
    public Task<HttpResponseData> Financials(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/cards/{cardId:guid}/financials")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonOrNotFoundAsync(await _settings.FinancialsAsync(viewer, cardId, ct)));

    [Function("JbJobFolder")]
    public Task<HttpResponseData> JobFolder(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/cards/{cardId:guid}/folder")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonOrNotFoundAsync(await _sharePoint.FolderAsync(viewer, cardId, req.Query["path"], ct)));

    [Function("JbCreateJobFolder")]
    public Task<HttpResponseData> CreateJobFolder(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "jb/cards/{cardId:guid}/folder")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonOrNotFoundAsync(await _sharePoint.CreateFolderAsync(viewer, cardId, ct)));

    [Function("JbListTags")]
    public Task<HttpResponseData> ListTags(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/tags")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) => await req.JsonAsync(new { tags = await _tags.ListAsync(viewer, ct) }));

    [Function("JbAddTag")]
    public Task<HttpResponseData> AddTag(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "jb/cards/{cardId:guid}/tags")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
        {
            var tags = await _tags.AddAsync(viewer, cardId, (await req.ReadJsonAsync<JbTagRequest>()).Name, ct);
            return tags is null ? await req.NotFoundJsonAsync() : await req.JsonAsync(new { tags });
        });

    [Function("JbRemoveTag")]
    public Task<HttpResponseData> RemoveTag(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "jb/cards/{cardId:guid}/tags/remove")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
        {
            var tags = await _tags.RemoveAsync(viewer, cardId, (await req.ReadJsonAsync<JbTagRequest>()).Name, ct);
            return tags is null ? await req.NotFoundJsonAsync() : await req.JsonAsync(new { tags });
        });
}
