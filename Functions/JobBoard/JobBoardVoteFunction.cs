using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Models.Enums;
using Panwar.Api.Services;
using Panwar.Api.Shared.Extensions;

namespace Panwar.Api.Functions.JobBoard;

public class JobBoardVoteFunction
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly IJobBoardVoteService _votes;

    public JobBoardVoteFunction(IJobBoardVoteService votes)
    {
        _votes = votes;
    }

    [Function("GetJobBoardVote")]
    public async Task<HttpResponseData> Get(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "job-board-vote")] HttpRequestData req,
        FunctionContext context)
    {
        if (GetEmployeeId(req, context) is not { } userId) return await req.CreateForbiddenResponseAsync();

        var result = await _votes.GetAsync(userId, req.HasRole(context, "panwar-admin"), context.CancellationToken);
        var resp = req.CreateResponse(HttpStatusCode.OK);
        await resp.WriteAsJsonAsync(result);
        return resp;
    }

    [Function("SaveJobBoardVote")]
    public async Task<HttpResponseData> Save(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "job-board-vote")] HttpRequestData req,
        FunctionContext context)
    {
        if (GetEmployeeId(req, context) is not { } userId) return await req.CreateForbiddenResponseAsync();

        var body = await new StreamReader(req.Body).ReadToEndAsync();
        var data = JsonSerializer.Deserialize<JobBoardVoteWriteRequest>(body, JsonOptions);
        if (data is null) return await BadRequest(req, "Request body required");

        try
        {
            var vote = await _votes.SaveAsync(userId, data, context.CancellationToken);
            var resp = req.CreateResponse(HttpStatusCode.OK);
            await resp.WriteAsJsonAsync(vote);
            return resp;
        }
        catch (JobBoardVoteValidationException ex)
        {
            return await BadRequest(req, ex.Message);
        }
    }

    private static Guid? GetEmployeeId(HttpRequestData req, FunctionContext context)
        => req.GetUserType(context) == UserType.Employee ? req.GetUserId(context) : null;

    private static async Task<HttpResponseData> BadRequest(HttpRequestData req, string message)
    {
        var resp = req.CreateResponse(HttpStatusCode.BadRequest);
        await resp.WriteAsJsonAsync(new { error = message });
        return resp;
    }
}
