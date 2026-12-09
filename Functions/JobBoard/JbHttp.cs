using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Panwar.Api.Models.Enums;
using Panwar.Api.Services.JobBoard;
using Panwar.Api.Shared.Extensions;

namespace Panwar.Api.Functions.JobBoard;

public static class JbHttp
{
    public static Task<HttpResponseData> Staff(HttpRequestData req, FunctionContext context, IJbViewerService viewers,
        Func<JbViewer, CancellationToken, Task<HttpResponseData>> action)
        => Handle(req, context, viewers, false, action);

    public static Task<HttpResponseData> Admin(HttpRequestData req, FunctionContext context, IJbViewerService viewers,
        Func<JbViewer, CancellationToken, Task<HttpResponseData>> action)
        => Handle(req, context, viewers, true, action);

    private static async Task<HttpResponseData> Handle(HttpRequestData req, FunctionContext context, IJbViewerService viewers,
        bool adminOnly, Func<JbViewer, CancellationToken, Task<HttpResponseData>> action)
    {
        if (req.GetUserType(context) != UserType.Employee || req.GetUserId(context) is not { } userId)
            return await req.CreateForbiddenResponseAsync();

        try
        {
            var viewer = await viewers.GetAsync(userId, req.GetRoles(context), context.CancellationToken);
            if (viewer is null || (adminOnly && !viewer.IsAdmin)) return await req.CreateForbiddenResponseAsync();
            return await action(viewer, context.CancellationToken);
        }
        catch (RequestValidationException ex)
        {
            return await req.JsonAsync(new { error = ex.Message }, HttpStatusCode.BadRequest);
        }
    }
}
