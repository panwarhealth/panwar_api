using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Services;

namespace Panwar.Api.Functions.Xmas;

public class XmasScoreFunction
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly IXmasScoreService _scores;

    public XmasScoreFunction(IXmasScoreService scores)
    {
        _scores = scores;
    }

    [Function("GetXmasScores")]
    public async Task<HttpResponseData> Get(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "xmas/scores")] HttpRequestData req,
        FunctionContext context)
    {
        var resp = req.CreateResponse(HttpStatusCode.OK);
        await resp.WriteAsJsonAsync(await _scores.TopAsync(context.CancellationToken));
        return resp;
    }

    [Function("SubmitXmasScore")]
    public async Task<HttpResponseData> Submit(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "xmas/scores")] HttpRequestData req,
        FunctionContext context)
    {
        XmasScoreWriteRequest? data;
        try
        {
            data = await JsonSerializer.DeserializeAsync<XmasScoreWriteRequest>(req.Body, JsonOptions, context.CancellationToken);
        }
        catch (JsonException)
        {
            data = null;
        }
        if (data is null) return await BadRequest(req, "Request body required.");

        try
        {
            var resp = req.CreateResponse(HttpStatusCode.OK);
            await resp.WriteAsJsonAsync(await _scores.SubmitAsync(data, context.CancellationToken));
            return resp;
        }
        catch (XmasScoreValidationException ex)
        {
            return await BadRequest(req, ex.Message);
        }
    }

    private static async Task<HttpResponseData> BadRequest(HttpRequestData req, string message)
    {
        var resp = req.CreateResponse(HttpStatusCode.BadRequest);
        await resp.WriteAsJsonAsync(new { error = message });
        return resp;
    }
}
