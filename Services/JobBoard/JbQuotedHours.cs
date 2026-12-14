namespace Panwar.Api.Services.JobBoard;

public static class JbQuotedHours
{
    private const string Line = "Quoted hours";
    private const string Placeholder = "XXX";

    public static string Fill(string description, decimal hours)
        => string.Join('\n', description.Split('\n').Select(line =>
            line.Contains(Line, StringComparison.OrdinalIgnoreCase) ? line.Replace(Placeholder, hours.ToString("0.##")) : line));
}
