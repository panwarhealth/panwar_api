using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Services.JobBoard;
using Panwar.Api.Shared.Extensions;

namespace Panwar.Api.Functions.JobBoard;

public class JbStepsFunction
{
    private readonly IJbViewerService _viewers;
    private readonly IJbStepService _steps;

    public JbStepsFunction(IJbViewerService viewers, IJbStepService steps)
    {
        _viewers = viewers;
        _steps = steps;
    }

    [Function("JbAddStep")]
    public Task<HttpResponseData> Add(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "jb/cards/{cardId:guid}/steps")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonOrNotFoundAsync(await _steps.AddAsync(viewer, cardId, await req.ReadJsonAsync<JbStepWriteRequest>(), ct), HttpStatusCode.Created));

    [Function("JbReorderSteps")]
    public Task<HttpResponseData> Reorder(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/cards/{cardId:guid}/steps/order")] HttpRequestData req, FunctionContext context, Guid cardId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonOrNotFoundAsync(await _steps.ReorderAsync(viewer, cardId, (await req.ReadJsonAsync<JbStepOrderRequest>()).Ids, ct)));

    [Function("JbUpdateStep")]
    public Task<HttpResponseData> Update(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/steps/{stepId:guid}")] HttpRequestData req, FunctionContext context, Guid stepId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonOrNotFoundAsync(await _steps.UpdateAsync(viewer, stepId, await req.ReadJsonAsync<JbStepWriteRequest>(), ct)));

    [Function("JbTickStep")]
    public Task<HttpResponseData> Tick(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/steps/{stepId:guid}/done")] HttpRequestData req, FunctionContext context, Guid stepId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonOrNotFoundAsync(await _steps.SetDoneAsync(viewer, stepId, (await req.ReadJsonAsync<JbStepDoneRequest>()).Done, ct)));

    [Function("JbShiftLaterSteps")]
    public Task<HttpResponseData> ShiftLater(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "jb/steps/{stepId:guid}/shift-later")] HttpRequestData req, FunctionContext context, Guid stepId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonOrNotFoundAsync(await _steps.ShiftLaterAsync(viewer, stepId, (await req.ReadJsonAsync<JbShiftRequest>()).Days, ct)));

    [Function("JbDeleteStep")]
    public Task<HttpResponseData> Delete(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "jb/steps/{stepId:guid}")] HttpRequestData req, FunctionContext context, Guid stepId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonOrNotFoundAsync(await _steps.DeleteAsync(viewer, stepId, ct)));
}
