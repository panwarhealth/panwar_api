using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Services.JobBoard;
using Panwar.Api.Shared.Extensions;

namespace Panwar.Api.Functions.JobBoard;

public class JbTemplatesFunction
{
    private readonly IJbViewerService _viewers;
    private readonly IJbTemplateService _templates;

    public JbTemplatesFunction(IJbViewerService viewers, IJbTemplateService templates)
    {
        _viewers = viewers;
        _templates = templates;
    }

    [Function("JbListTemplates")]
    public Task<HttpResponseData> List(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/templates")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (_, ct) => await req.JsonAsync(new { templates = await _templates.ListAsync(ct) }));

    [Function("JbSaveTemplateFromCard")]
    public Task<HttpResponseData> SaveFromCard(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "jb/cards/{cardId:guid}/save-template")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonOrNotFoundAsync(await _templates.SaveFromCardAsync(viewer, cardId, (await req.ReadJsonAsync<JbSaveTemplateRequest>()).Name, ct), HttpStatusCode.Created));

    [Function("JbApplyTemplate")]
    public Task<HttpResponseData> Apply(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "jb/cards/{cardId:guid}/apply-template")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonOrNotFoundAsync(await _templates.ApplyAsync(viewer, cardId, await req.ReadJsonAsync<JbApplyTemplateRequest>(), ct)));

    [Function("JbCreateTemplate")]
    public Task<HttpResponseData> Create(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "jb/templates")] HttpRequestData req, FunctionContext context)
        => JbHttp.Admin(req, context, _viewers, async (viewer, ct) =>
            await req.JsonAsync(await _templates.CreateAsync(viewer, await req.ReadJsonAsync<JbTemplateWriteRequest>(), ct), HttpStatusCode.Created));

    [Function("JbUpdateTemplate")]
    public Task<HttpResponseData> Update(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/templates/{templateId:guid}")] HttpRequestData req, FunctionContext context, Guid templateId)
        => JbHttp.Admin(req, context, _viewers, async (_, ct) =>
            await req.JsonOrNotFoundAsync(await _templates.UpdateAsync(templateId, await req.ReadJsonAsync<JbTemplateWriteRequest>(), ct)));

    [Function("JbDeleteTemplate")]
    public Task<HttpResponseData> Delete(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "jb/templates/{templateId:guid}")] HttpRequestData req, FunctionContext context, Guid templateId)
        => JbHttp.Admin(req, context, _viewers, async (_, ct) => await JbHttp.NoContentOrNotFound(req, await _templates.DeleteAsync(templateId, ct)));
}
