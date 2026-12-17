using Microsoft.Extensions.Configuration;

namespace Panwar.Api.Services;

public static class JobsPaths
{
    public static string[] From(IConfiguration configuration)
    {
        var paths = (configuration["SHAREPOINT_JOBS_PATH"] ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return paths.Length > 0 ? paths : throw new InvalidOperationException("SHAREPOINT_JOBS_PATH not configured");
    }
}
