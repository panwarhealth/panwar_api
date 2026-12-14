using Panwar.Api.Infrastructure.CloudflareR2;

namespace Panwar.Api.Services.JobBoard.Trello;

public class JbTrelloFileCopier
{
    private const int Parallel = 6;

    private readonly TrelloApi _trello;
    private readonly ICloudflareR2Service _files;
    private readonly Action<string> _log;

    public JbTrelloFileCopier(TrelloApi trello, ICloudflareR2Service files, Action<string> log)
    {
        _trello = trello;
        _files = files;
        _log = log;
    }

    public async Task<JbTrelloFileReport> CopyAsync(IReadOnlyList<JbTrelloUpload> uploads, CancellationToken cancellationToken = default)
    {
        var copied = 0;
        var already = 0;
        var failed = new List<string>();
        var folder = Directory.CreateTempSubdirectory("trello-files").FullName;
        var done = 0;
        try
        {
            await System.Threading.Tasks.Parallel.ForEachAsync(
                uploads.OrderByDescending(u => u.OnOpenCard),
                new ParallelOptions { MaxDegreeOfParallelism = Parallel, CancellationToken = cancellationToken },
                async (upload, ct) =>
                {
                    try
                    {
                        if (await _files.ExistsAsync(upload.Key, ct))
                        {
                            Interlocked.Increment(ref already);
                        }
                        else
                        {
                            var path = Path.Combine(folder, Guid.NewGuid().ToString("N"));
                            try
                            {
                                await _trello.DownloadAsync(upload.Url, path, ct);
                                await _files.UploadFileAsync(upload.Key, path, upload.ContentType is { Length: > 0 } type ? type : "application/octet-stream", ct);
                                Interlocked.Increment(ref copied);
                            }
                            finally
                            {
                                File.Delete(path);
                            }
                        }
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        lock (failed) failed.Add($"{upload.Key}: {ex.Message}");
                    }
                    var count = Interlocked.Increment(ref done);
                    if (count % 100 == 0) _log($"Files {count}/{uploads.Count}");
                });
        }
        finally
        {
            Directory.Delete(folder, true);
        }
        return new JbTrelloFileReport(uploads.Count, copied, already, failed);
    }
}

public sealed record JbTrelloFileReport(int Total, int Copied, int AlreadyCopied, List<string> Failed);
