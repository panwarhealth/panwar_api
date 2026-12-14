using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Panwar.Api.Infrastructure.CloudflareR2;
using Panwar.Api.Data;
using Panwar.Api.Services.JobBoard.Trello;

const string MainBoard = "5c46680d60218438213225cb";

var write = args.Contains("--write");
var copyFiles = args.Contains("--files");
var connection = args.SkipWhile(a => a != "--connection").Skip(1).FirstOrDefault();
var output = args.SkipWhile(a => a != "--report").Skip(1).FirstOrDefault() ?? "trello-import-report.json";
if (connection is null || (copyFiles && !write))
{
    Console.Error.WriteLine("Usage: dotnet run -- --connection \"<postgres connection string>\" [--write [--files]] [--report file.json]");
    Console.Error.WriteLine("Without --write nothing is saved and the report shows what would happen.");
    Console.Error.WriteLine("--files also copies Trello uploads to R2, skipping files already there. Expect several hours for the first run.");
    return 1;
}

var settings = JsonDocument.Parse(File.ReadAllText(Path.Combine("..", "..", "local.settings.json"))).RootElement.GetProperty("Values");
string Setting(string key) => settings.TryGetProperty(key, out var value) && value.GetString() is { Length: > 0 } text
    ? text
    : throw new InvalidOperationException($"{key} is missing from local.settings.json");

var target = new NpgsqlConnectionStringBuilder(connection);
Console.WriteLine($"Database: {target.Host}:{target.Port}/{target.Database} ({(write ? "WRITE" : "dry run")})");

var dataSource = new NpgsqlDataSourceBuilder(connection).EnableDynamicJson().Build();
var options = new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(dataSource).Options;
await using var context = new AppDbContext(options);
using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(30) };
var trello = new TrelloApi(http, Setting("TRELLO_API_KEY"), Setting("TRELLO_TOKEN"));
var started = DateTime.UtcNow;
void Log(string line) => Console.WriteLine($"[{DateTime.UtcNow - started:hh\\:mm\\:ss}] {line}");
var import = new JbTrelloImportService(context, trello, Log);

var (report, uploads) = await import.ImportAsync(MainBoard, !write);
JbTrelloFileReport? files = null;
if (copyFiles)
{
    var r2Settings = new ConfigurationBuilder().AddInMemoryCollection(
        new[] { "CLOUDFLARE_R2_ACCOUNT_ID", "CLOUDFLARE_R2_ACCESS_KEY", "CLOUDFLARE_R2_SECRET_KEY", "CLOUDFLARE_R2_BUCKET" }
            .Select(key => new KeyValuePair<string, string?>(key, Setting(key)))).Build();
    var r2 = new CloudflareR2Service(r2Settings, NullLogger<CloudflareR2Service>.Instance);
    files = await new JbTrelloFileCopier(trello, r2, Log).CopyAsync(uploads);
}
await File.WriteAllTextAsync(output, JsonSerializer.Serialize(new { report, files }, new JsonSerializerOptions { WriteIndented = true }));

foreach (var board in report.Boards)
    Console.WriteLine($"{board.Name}: cards {board.ImportedCards}/{board.TrelloCards}, comments {board.ImportedComments}/{board.TrelloComments}, cards with a comment gap {board.CardsWithCommentGap}");
if (files is not null)
    Console.WriteLine($"Files: {files.Copied} copied, {files.AlreadyCopied} already in R2, {files.Failed.Count} failed of {files.Total}");
Console.WriteLine($"Report written to {Path.GetFullPath(output)}");
return 0;
