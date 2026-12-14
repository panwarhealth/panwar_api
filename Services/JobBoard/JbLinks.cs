using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;

namespace Panwar.Api.Services.JobBoard;

public static class JbLinks
{
    private const int MaxTitle = 300;
    private const int MaxUrl = 2000;

    public static JbLink Create(Guid cardId, Guid? commentId, JbLinkWrite data, int sortOrder)
    {
        var url = data.Url.Trim();
        if (url.Length > MaxUrl || !Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            throw new JbValidationException("Links must start with https://");
        var title = data.Title.Trim();
        if (title.Length == 0) title = url;
        return new JbLink
        {
            Id = Guid.NewGuid(),
            CardId = cardId,
            CommentId = commentId,
            Title = title.Length > MaxTitle ? title[..MaxTitle] : title,
            Url = url,
            SortOrder = sortOrder,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static JbLinkDto ToDto(JbLink link) => new(link.Id, link.Title, link.Url, link.FileKey is not null);
}
