using System.Globalization;
using System.Text.RegularExpressions;

namespace Panwar.Api.Services.JobBoard.Trello;

public static class JbTrelloRules
{
    private static readonly TimeZoneInfo Sydney = TimeZoneInfo.FindSystemTimeZoneById("Australia/Sydney");
    private static readonly Regex CodedName = new(@"^\s*([A-Za-z]{1,10}\d{2,6})\s*[|\-–]\s*(.+)$");
    private static readonly Regex WithPerson = new(@"^\s*WITH\s+([A-Za-z]+)\s*$", RegexOptions.IgnoreCase);
    private static readonly Regex ThisWeek = new(@"^\s*([A-Za-z]+)\s+THIS\s+WEEK\s*$", RegexOptions.IgnoreCase);
    private static readonly Regex NextWeek = new(@"^\s*([A-Za-z]+)\s+NEXT\s+WEEK\s*$", RegexOptions.IgnoreCase);
    private static readonly Regex MarkdownLink = new(@"\[([^\]]*)\]\((https?://[^\s)]+)(?:\s+""[^""]*"")?\)");
    private static readonly Regex BareUrl = new(@"(?<![(\w])https?://[^\s<>()\[\]]+");
    private static readonly Regex MarkdownEscape = new(@"\\([\\`*_{}\[\]()#+\-.!>|~])");
    private static readonly Regex Mention = new(@"(?<![\w@])@([A-Za-z0-9_]+)");

    public static (string? Code, string Title) SplitName(string name)
    {
        var match = CodedName.Match(name);
        return match.Success ? (match.Groups[1].Value.ToUpperInvariant(), match.Groups[2].Value.Trim()) : (null, name.Trim());
    }

    public static string? ListOwner(string listName)
    {
        var match = WithPerson.Match(listName);
        if (!match.Success) match = ThisWeek.Match(listName);
        return match.Success ? match.Groups[1].Value : null;
    }

    public static string? NextWeekOwner(string listName)
    {
        var match = NextWeek.Match(listName);
        return match.Success ? match.Groups[1].Value : null;
    }

    public static (string Text, List<Guid> MentionIds) Mentions(string text, IReadOnlyDictionary<string, (Guid Id, string FirstName)> byUsername)
    {
        var ids = new List<Guid>();
        var converted = Mention.Replace(text, m =>
        {
            if (!byUsername.TryGetValue(m.Groups[1].Value.ToLowerInvariant(), out var person)) return m.Value;
            if (!ids.Contains(person.Id)) ids.Add(person.Id);
            return "@" + person.FirstName;
        });
        return (converted, ids);
    }

    public static (string Text, List<(string Title, string Url)> Links) CommentLinks(string text)
    {
        var links = new List<(string Title, string Url)>();
        var plain = MarkdownLink.Replace(text, m =>
        {
            var label = m.Groups[1].Value.Trim();
            var url = m.Groups[2].Value;
            if (url.Length <= 2000) links.Add((label.Length == 0 || label == url ? url : label, url));
            return label.Length == 0 ? url : label;
        });
        foreach (Match bare in BareUrl.Matches(plain))
            if (bare.Value.Length <= 2000 && links.All(l => l.Url != bare.Value)) links.Add((bare.Value, bare.Value));
        return (Unmark(plain), links.Select(l => (Unmark(l.Title), l.Url)).ToList());
    }

    public static string StepText(string text, IReadOnlyDictionary<string, (Guid Id, string FirstName)> byUsername)
        => Mentions(Unmark(text.Trim()), byUsername).Text;

    private static string Unmark(string text) => MarkdownEscape.Replace(text.Replace("**", ""), "$1");

    public static DateOnly SydneyDate(DateTime utc)
        => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Sydney));

    public static DateTime CreatedAt(string trelloId)
        => DateTimeOffset.FromUnixTimeSeconds(long.Parse(trelloId[..8], NumberStyles.HexNumber, CultureInfo.InvariantCulture)).UtcDateTime;

    public static string FileKey(string attachmentId, string fileName)
    {
        var safe = new string(fileName.Select(c => char.IsLetterOrDigit(c) || c is '.' or '-' or '_' ? c : '_').ToArray()).Trim('_');
        return $"job-board/trello/{attachmentId}/{Clip(safe.Length == 0 ? "file" : safe, 200)}";
    }

    public static string Clip(string text, int max) => text.Length <= max ? text : text[..(max - 1)] + "…";
}
