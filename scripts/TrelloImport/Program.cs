using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Panwar.Api.Data;
using Panwar.Api.Services.JobBoard.Trello;

const string MainBoard = "5c46680d60218438213225cb";

var write = args.Contains("--write");
var connection = args.SkipWhile(a => a != "--connection").Skip(1).FirstOrDefault();
var output = args.SkipWhile(a => a != "--report").Skip(1).FirstOrDefault() ?? "trello-import-report.json";
if (connection is null)
{
    Console.Error.WriteLine("Usage: dotnet run -- --connection \"<postgres connection string>\" [--write] [--report file.json]");
    Console.Error.WriteLine("Without --write nothing is saved and the report shows what would happen.");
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
using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
var trello = new TrelloApi(http, Setting("TRELLO_API_KEY"), Setting("TRELLO_TOKEN"));
var started = DateTime.UtcNow;
var import = new JbTrelloImportService(context, trello, line => Console.WriteLine($"[{DateTime.UtcNow - started:mm\\:ss}] {line}"));

var report = await import.ImportAsync(MainBoard, !write);
await File.WriteAllTextAsync(output, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));

foreach (var board in report.Boards)
    Console.WriteLine($"{board.Name}: cards {board.ImportedCards}/{board.TrelloCards}, comments {board.ImportedComments}/{board.TrelloComments}, cards with a comment gap {board.CardsWithCommentGap}");
Console.WriteLine($"Report written to {Path.GetFullPath(output)}");
return 0;
