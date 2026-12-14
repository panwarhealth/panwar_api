using System.Net.Http.Json;
using System.Text.Json;

namespace Panwar.Api.Services.JobBoard.Trello;

public class TrelloApi
{
    private const string BaseUrl = "https://api.trello.com/1";
    private const int ActionPage = 1000;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly string _key;
    private readonly string _token;

    public TrelloApi(HttpClient http, string key, string token)
    {
        _http = http;
        _key = key;
        _token = token;
    }

    public Task<TrelloBoard> BoardAsync(string boardId, CancellationToken cancellationToken = default)
        => GetAsync<TrelloBoard>($"/boards/{boardId}?fields=name,closed,idOrganization,prefs", cancellationToken);

    public Task<List<TrelloBoard>> WorkspaceBoardsAsync(string organizationId, CancellationToken cancellationToken = default)
        => GetAsync<List<TrelloBoard>>($"/organizations/{organizationId}/boards?filter=all&fields=name,closed,idOrganization,prefs", cancellationToken);

    public Task<List<TrelloList>> ListsAsync(string boardId, CancellationToken cancellationToken = default)
        => GetAsync<List<TrelloList>>($"/boards/{boardId}/lists?filter=all&fields=name,closed,pos", cancellationToken);

    public Task<List<TrelloCard>> CardsAsync(string boardId, CancellationToken cancellationToken = default)
        => GetAsync<List<TrelloCard>>(
            $"/boards/{boardId}/cards/all?fields=name,desc,idList,closed,pos,dateLastActivity,isTemplate,idMembers,badges"
            + "&checklists=all&checklist_fields=name,pos&checkItem_fields=name,state,pos,due,idMember"
            + "&attachments=true&attachment_fields=name,url,isUpload,pos,date,mimeType,bytes", cancellationToken);

    public Task<List<TrelloMember>> MembersAsync(string boardId, CancellationToken cancellationToken = default)
        => GetAsync<List<TrelloMember>>($"/boards/{boardId}/members?fields=fullName,username", cancellationToken);

    public Task<TrelloMember?> MemberAsync(string memberId, CancellationToken cancellationToken = default)
        => GetAsync<TrelloMember?>($"/members/{memberId}?fields=fullName,username", cancellationToken, allowMissing: true);

    public async Task<List<TrelloComment>> CommentsAsync(string boardId, CancellationToken cancellationToken = default)
    {
        var all = new List<TrelloComment>();
        string? before = null;
        while (true)
        {
            var page = await GetAsync<List<TrelloComment>>(
                $"/boards/{boardId}/actions?filter=commentCard,copyCommentCard&limit={ActionPage}&memberCreator_fields=fullName,username"
                + (before is null ? "" : $"&before={before}"), cancellationToken);
            all.AddRange(page);
            if (page.Count < ActionPage) return all;
            before = page[^1].Id;
        }
    }

    public Task<List<TrelloComment>> CardCommentsAsync(string cardId, CancellationToken cancellationToken = default)
        => GetAsync<List<TrelloComment>>($"/cards/{cardId}/actions?filter=commentCard,copyCommentCard&limit={ActionPage}&memberCreator_fields=fullName,username", cancellationToken);

    public async Task DownloadAsync(string url, string path, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.TryAddWithoutValidation("Authorization", $"OAuth oauth_consumer_key=\"{_key}\", oauth_token=\"{_token}\"");
        using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new JbValidationException($"Trello said {(int)response.StatusCode} for a file download");
        await using var file = File.Create(path);
        await response.Content.CopyToAsync(file, cancellationToken);
    }

    private async Task<T> GetAsync<T>(string path, CancellationToken cancellationToken, bool allowMissing = false)
    {
        var url = $"{BaseUrl}{path}{(path.Contains('?') ? '&' : '?')}key={Uri.EscapeDataString(_key)}&token={Uri.EscapeDataString(_token)}";
        using var response = await _http.GetAsync(url, cancellationToken);
        if (allowMissing && response.StatusCode == System.Net.HttpStatusCode.NotFound) return default!;
        if (!response.IsSuccessStatusCode)
            throw new JbValidationException($"Trello said {(int)response.StatusCode} for {path.Split('?')[0]}");
        return await response.Content.ReadFromJsonAsync<T>(Json, cancellationToken) ?? throw new JbValidationException("Trello sent an empty reply");
    }
}

public sealed record TrelloBoard(string Id, string Name, bool Closed, string? IdOrganization, TrelloBoardPrefs? Prefs);
public sealed record TrelloBoardPrefs(string? PermissionLevel);
public sealed record TrelloList(string Id, string Name, bool Closed, double Pos);
public sealed record TrelloMember(string Id, string? FullName, string? Username);
public sealed record TrelloBadges(int Comments);
public sealed record TrelloCheckItem(string Id, string Name, string State, double Pos, DateTime? Due, string? IdMember);
public sealed record TrelloChecklist(string Id, string Name, double Pos, List<TrelloCheckItem> CheckItems);
public sealed record TrelloAttachment(string Id, string? Name, string? Url, bool IsUpload, double Pos, DateTime? Date, string? MimeType, long? Bytes);
public sealed record TrelloCard(string Id, string Name, string? Desc, string IdList, bool Closed, double Pos, DateTime? DateLastActivity,
    bool IsTemplate, List<string> IdMembers, TrelloBadges? Badges, List<TrelloChecklist> Checklists, List<TrelloAttachment> Attachments);
public sealed record TrelloCommentData(string? Text, TrelloRef? Card, DateTime? DateLastEdited);
public sealed record TrelloRef(string Id);
public sealed record TrelloComment(string Id, string IdMemberCreator, DateTime Date, TrelloCommentData Data, TrelloMember? MemberCreator);
