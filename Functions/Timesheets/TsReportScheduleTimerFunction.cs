using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Panwar.Api.Services.Timesheets;

namespace Panwar.Api.Functions.Timesheets;

public class TsReportScheduleTimerFunction
{
    private readonly ITsReportScheduleSender _sender;
    private readonly ILogger<TsReportScheduleTimerFunction> _logger;

    public TsReportScheduleTimerFunction(ITsReportScheduleSender sender, ILogger<TsReportScheduleTimerFunction> logger)
    {
        _sender = sender;
        _logger = logger;
    }

    [Function("TsReportScheduleTick")]
    public async Task Send([TimerTrigger("0 */5 * * * *")] TimerInfo timer, FunctionContext context)
    {
        try
        {
            await _sender.SendDueAsync(context.CancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Scheduled report send failed");
        }
    }
}
