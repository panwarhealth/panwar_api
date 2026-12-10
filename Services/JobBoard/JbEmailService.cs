using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Panwar.Api.Data;

namespace Panwar.Api.Services.JobBoard;

public interface IJbEmailService
{
    Task<int> SendUnreadAsync(CancellationToken cancellationToken = default);
}

public class JbEmailService : IJbEmailService
{
    private static readonly TimeSpan Wait = TimeSpan.FromHours(2);

    private readonly AppDbContext _context;
    private readonly IJbPeopleService _people;
    private readonly IEmailService _email;
    private readonly IConfiguration _configuration;
    private readonly ILogger<JbEmailService> _logger;

    public JbEmailService(AppDbContext context, IJbPeopleService people, IEmailService email, IConfiguration configuration, ILogger<JbEmailService> logger)
    {
        _context = context;
        _people = people;
        _email = email;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<int> SendUnreadAsync(CancellationToken cancellationToken = default)
    {
        var cutoff = DateTime.UtcNow - Wait;
        var due = await _context.JbNotifications
            .Where(n => n.Email && n.ReadAt == null && n.EmailedAt == null && n.CreatedAt <= cutoff)
            .Include(n => n.Person)
            .Include(n => n.Actor)
            .Include(n => n.Card).ThenInclude(c => c.Access)
            .OrderBy(n => n.CreatedAt)
            .ToListAsync(cancellationToken);
        if (due.Count == 0) return 0;

        var audience = await _people.AudienceAsync(cancellationToken);
        var sent = 0;
        foreach (var group in due.GroupBy(n => n.PersonId))
        {
            var person = group.First().Person;
            var now = DateTime.UtcNow;
            if (!audience.ContainsKey(person.Id) || person.Email is null)
            {
                foreach (var n in group) n.EmailedAt = now;
                continue;
            }

            var isAdmin = audience[person.Id];
            var hidden = group.Where(n => n.Card.IsPrivate && !isAdmin && n.Card.Access.All(a => a.PersonId != person.Id)).ToList();
            foreach (var n in hidden) n.EmailedAt = now;
            var items = group.Except(hidden).ToList();
            if (items.Count == 0) continue;
            var subject = items.Count == 1
                ? $"{Line(items[0].Actor?.FirstName, items[0].Text)} on {Label(items[0].Card.Code, items[0].Card.Title)}"
                : $"You have {items.Count} unread job board notifications";
            try
            {
                await _email.SendHtmlEmailAsync(person.Email, subject, Body(items.Select(n =>
                    (Line(n.Actor?.FirstName, n.Text), Label(n.Card.Code, n.Card.Title), n.CardId, n.CommentId))), cancellationToken);
                foreach (var n in items) n.EmailedAt = now;
                sent++;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Job board email to person {PersonId} failed; it will be retried on the next run", person.Id);
            }
        }
        await _context.SaveChangesAsync(cancellationToken);
        return sent;
    }

    private static string Line(string? actor, string text)
    {
        var line = actor is null ? text : $"{actor} {text}";
        return char.ToUpperInvariant(line[0]) + line[1..];
    }

    private static string Label(string? code, string title) => string.IsNullOrEmpty(code) ? title : $"{code} | {title}";

    private string Body(IEnumerable<(string Line, string Card, Guid CardId, Guid? CommentId)> items)
    {
        string E(string s) => WebUtility.HtmlEncode(s);
        var portal = _configuration["EMPLOYEE_PORTAL_URL"];
        var rows = string.Join("", items.Select(i =>
        {
            var url = $"{portal}/app/board?card={i.CardId}" + (i.CommentId is { } c ? $"&comment={c}" : "");
            return $"""<p style="margin:0 0 14px"><b>{E(i.Card)}</b><br>{E(i.Line)}<br><a href="{url}" style="color:#702f8f">Open the card</a></p>""";
        }));
        return $"""
            <div style="font-family:Arial,sans-serif;font-size:15px;color:#454646;line-height:1.5">
              <p>You haven't opened these on the job board yet.</p>
              {rows}
              <p style="font-size:13px;color:#6a6b6d">You can change which emails you get in the job board notification settings.</p>
            </div>
            """;
    }
}
