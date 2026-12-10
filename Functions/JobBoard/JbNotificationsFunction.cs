using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Services.JobBoard;
using Panwar.Api.Shared.Extensions;

namespace Panwar.Api.Functions.JobBoard;

public class JbNotificationsFunction
{
    private readonly IJbViewerService _viewers;
    private readonly IJbBellService _bell;
    private readonly IJbReminderService _reminders;
    private readonly IJbEmailService _emails;
    private readonly ILogger<JbNotificationsFunction> _logger;

    public JbNotificationsFunction(IJbViewerService viewers, IJbBellService bell, IJbReminderService reminders, IJbEmailService emails,
        ILogger<JbNotificationsFunction> logger)
    {
        _viewers = viewers;
        _bell = bell;
        _reminders = reminders;
        _emails = emails;
        _logger = logger;
    }

    [Function("JbBell")]
    public Task<HttpResponseData> Bell(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/notifications")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) => await req.JsonAsync(await _bell.GetAsync(viewer, ct)));

    [Function("JbReadAll")]
    public Task<HttpResponseData> ReadAll(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/notifications/read")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
        {
            await _bell.MarkReadAsync(viewer, null, ct);
            return req.CreateResponse(HttpStatusCode.NoContent);
        });

    [Function("JbReadOne")]
    public Task<HttpResponseData> ReadOne(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/notifications/{notificationId:guid}/read")] HttpRequestData req, FunctionContext context, Guid notificationId)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
        {
            await _bell.MarkReadAsync(viewer, notificationId, ct);
            return req.CreateResponse(HttpStatusCode.NoContent);
        });

    [Function("JbNotifySettings")]
    public Task<HttpResponseData> Settings(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "jb/me/notify-settings")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) => await req.JsonAsync(new { settings = await _bell.SettingsAsync(viewer, ct) }));

    [Function("JbSaveNotifySettings")]
    public Task<HttpResponseData> SaveSettings(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "jb/me/notify-settings")] HttpRequestData req, FunctionContext context)
        => JbHttp.Staff(req, context, _viewers, async (viewer, ct) =>
            await req.JsonAsync(new { settings = await _bell.SaveSettingsAsync(viewer, (await req.ReadJsonAsync<JbNotifySettingsRequest>()).Settings, ct) }));

    [Function("JbNotificationTick")]
    public async Task Tick([TimerTrigger("0 */5 * * * *")] TimerInfo timer, FunctionContext context)
    {
        try
        {
            await _reminders.CreateDueAsync(context.CancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Job board due reminders failed");
        }

        try
        {
            await _emails.SendUnreadAsync(context.CancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Job board unread emails failed");
        }
    }
}
