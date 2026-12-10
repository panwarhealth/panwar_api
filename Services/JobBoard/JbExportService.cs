using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Panwar.Api.Data;
using Panwar.Api.Services.Timesheets;

namespace Panwar.Api.Services.JobBoard;

public interface IJbExportService
{
    Task<byte[]> CsvAsync(CancellationToken cancellationToken = default);
    Task<byte[]> JsonAsync(CancellationToken cancellationToken = default);
}

public class JbExportService : IJbExportService
{
    private const string BoardId = "job-board";
    private const string BoardName = "Job Board";
    private static readonly string[] Columns =
    [
        "Card ID", "Card Name", "Card URL", "Card Description", "Labels", "Members", "Due Date", "Attachment Count", "Attachment Links",
        "Checklist Item Total Count", "Checklist Item Completed Count", "Vote Count", "Comment Count", "Last Activity Date", "List ID",
        "List Name", "Board ID", "Board Name", "Archived", "Start Date", "Due Complete", "Due Reminder"
    ];
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true };

    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public JbExportService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<byte[]> CsvAsync(CancellationToken cancellationToken = default)
    {
        var cards = await _context.JbCards.AsNoTracking()
            .Where(c => !c.Archived && !c.IsTemplate && !c.List.Archived)
            .OrderBy(c => c.List.SortOrder).ThenBy(c => c.SortOrder)
            .Select(c => new
            {
                c.Id, c.Code, c.Title, c.Description, c.UpdatedAt, c.ListId, ListName = c.List.Name,
                Members = c.Steps.Where(s => s.DoneAt == null && s.PersonId != null).Select(s => s.PersonId!.Value).ToList(),
                Steps = c.Steps.OrderBy(s => s.SortOrder).Select(s => new { s.DueDate, Done = s.DoneAt != null }).ToList(),
                Links = c.Links.OrderBy(l => l.CreatedAt).Select(l => l.Url).ToList(),
                Comments = c.Comments.Count(),
                Tags = c.Tags.Select(t => t.Tag.Name).OrderBy(n => n).ToList()
            })
            .ToListAsync(cancellationToken);

        var people = await _context.TsPeople.AsNoTracking().ToDictionaryAsync(p => p.Id, TsNames.Full, cancellationToken);
        var portal = _configuration["EMPLOYEE_PORTAL_URL"];
        var csv = new StringBuilder();
        csv.Append(string.Join(',', Columns)).Append('\n');
        foreach (var c in cards)
        {
            var last = c.Steps.LastOrDefault(s => s.DueDate is not null);
            string[] row =
            [
                c.Id.ToString("N"),
                string.IsNullOrEmpty(c.Code) ? c.Title : $"{c.Code} | {c.Title}",
                $"{portal}/app/board?card={c.Id}",
                c.Description,
                string.Join(", ", c.Tags),
                string.Join(", ", c.Members.Distinct().Select(id => people.GetValueOrDefault(id, ""))),
                last?.DueDate is { } due ? Iso(due.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)) : "",
                c.Links.Count.ToString(CultureInfo.InvariantCulture),
                string.Join(", ", c.Links),
                c.Steps.Count.ToString(CultureInfo.InvariantCulture),
                c.Steps.Count(s => s.Done).ToString(CultureInfo.InvariantCulture),
                "0",
                c.Comments.ToString(CultureInfo.InvariantCulture),
                Iso(c.UpdatedAt),
                c.ListId.ToString("N"),
                c.ListName,
                BoardId,
                BoardName,
                "false",
                "",
                last is { Done: true } ? "true" : "false",
                ""
            ];
            csv.Append(string.Join(',', row.Select(Cell))).Append('\n');
        }
        return Encoding.UTF8.GetBytes(csv.ToString());
    }

    public async Task<byte[]> JsonAsync(CancellationToken cancellationToken = default)
    {
        var people = await _context.TsPeople.AsNoTracking().ToDictionaryAsync(p => p.Id, TsNames.Full, cancellationToken);
        string? Name(Guid? id) => id is { } x ? people.GetValueOrDefault(x) : null;

        var lists = await _context.JbLists.AsNoTracking().OrderBy(l => l.SortOrder).ToListAsync(cancellationToken);
        var cards = await _context.JbCards.AsNoTracking().AsSplitQuery()
            .Include(c => c.Client)
            .Include(c => c.Job)
            .Include(c => c.Steps)
            .Include(c => c.Comments).ThenInclude(m => m.Reactions)
            .Include(c => c.Links)
            .Include(c => c.Tags).ThenInclude(t => t.Tag)
            .Include(c => c.Mirrors)
            .Include(c => c.Access)
            .Include(c => c.Followers)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
        var templates = await _context.JbTemplates.AsNoTracking().Include(t => t.Steps).OrderBy(t => t.Name).ToListAsync(cancellationToken);

        var dump = new
        {
            exportedAt = DateTime.UtcNow,
            lists = lists.Select(l => new { l.Id, l.Name, person = Name(l.PersonId), l.SortOrder, l.Archived }),
            cards = cards.Select(c => new
            {
                c.Id, c.ListId, c.Code, c.Title, c.Description, client = c.Client?.Name, job = c.Job?.Code,
                c.IsPrivate, c.IsTemplate, c.Archived, c.ShowOnSchedule, c.CreatedInJustin, createdBy = Name(c.CreatedById), c.CreatedAt, c.UpdatedAt,
                tags = c.Tags.Select(t => t.Tag.Name).Order(),
                mirrorListIds = c.Mirrors.Select(m => m.ListId),
                access = c.Access.Select(a => Name(a.PersonId)),
                followersAddedByAdmin = c.Followers.Select(f => Name(f.PersonId)),
                steps = c.Steps.OrderBy(s => s.SortOrder).Select(s => new { s.Text, person = Name(s.PersonId), s.DueDate, s.DoneAt, doneBy = Name(s.DoneById) }),
                links = c.Links.Where(l => l.CommentId == null).OrderBy(l => l.SortOrder).Select(l => new { l.Title, l.Url }),
                comments = c.Comments.OrderBy(m => m.CreatedAt).Select(m => new
                {
                    m.Id, author = Name(m.PersonId) ?? m.AuthorName, m.Body, m.CreatedAt, m.EditedAt,
                    mentions = m.MentionIds.Select(id => Name(id)),
                    reactions = m.Reactions.Select(r => new { r.Emoji, person = Name(r.PersonId) }),
                    attachments = c.Links.Where(l => l.CommentId == m.Id).Select(l => new { l.Title, l.Url })
                })
            }),
            templates = templates.Select(t => new { t.Name, steps = t.Steps.OrderBy(s => s.SortOrder).Select(s => new { s.Text, s.GapDays }) })
        };
        return JsonSerializer.SerializeToUtf8Bytes(dump, JsonOptions);
    }

    private static string Iso(DateTime value) => value.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);

    private static string Cell(string value)
        => value.IndexOfAny([',', '"', '\n', '\r']) < 0 ? value : $"\"{value.Replace("\"", "\"\"")}\"";
}
