using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Models.Enums;

namespace Panwar.Api.Services.JobBoard;

public interface IJbBellService
{
    Task<JbBellDto> GetAsync(JbViewer viewer, CancellationToken cancellationToken = default);
    Task MarkReadAsync(JbViewer viewer, Guid? notificationId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<JbNotifySettingDto>> SettingsAsync(JbViewer viewer, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<JbNotifySettingDto>> SaveSettingsAsync(JbViewer viewer, IReadOnlyList<JbNotifySettingDto> settings, CancellationToken cancellationToken = default);
}

public class JbBellService : IJbBellService
{
    private const int MaxItems = 100;
    private const int QuoteLength = 240;

    private readonly AppDbContext _context;

    public JbBellService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<JbBellDto> GetAsync(JbViewer viewer, CancellationToken cancellationToken = default)
    {
        var mine = _context.JbNotifications.AsNoTracking().Where(n => n.PersonId == viewer.PersonId && n.InBell);
        var visibleCards = _context.JbCards.VisibleTo(viewer).Select(c => c.Id);
        mine = mine.Where(n => visibleCards.Contains(n.CardId));

        var items = await mine
            .OrderByDescending(n => n.CreatedAt)
            .Take(MaxItems)
            .Select(n => new
            {
                n.Id, n.Kind, n.CardId, n.Card.Code, n.Card.Title, n.ActorId, n.Text, n.CommentId, n.CreatedAt, n.ReadAt,
                Client = n.Card.Job != null ? n.Card.Job.Client : n.Card.Client,
                Quote = n.CommentId == null ? null : _context.JbComments.Where(c => c.Id == n.CommentId).Select(c => c.Body).FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return new JbBellDto(
            await mine.CountAsync(n => n.ReadAt == null && n.Kind == JbNotificationKind.Tag, cancellationToken),
            await mine.CountAsync(n => n.ReadAt == null, cancellationToken),
            items.Select(n => new JbBellItemDto(
                n.Id, n.Kind, n.CardId, string.IsNullOrEmpty(n.Code) ? n.Title : $"{n.Code} | {n.Title}",
                n.Client is null ? null : new JbClientDto(n.Client.Id, n.Client.Name, n.Client.Color, n.Client.LogoUrl),
                n.ActorId, n.Text, n.CommentId,
                n.Quote is null || n.Quote.Length <= QuoteLength ? n.Quote : n.Quote[..QuoteLength] + "...",
                n.CreatedAt, n.ReadAt is not null)).ToList());
    }

    public async Task MarkReadAsync(JbViewer viewer, Guid? notificationId, CancellationToken cancellationToken = default)
    {
        var unread = _context.JbNotifications.Where(n => n.PersonId == viewer.PersonId && n.ReadAt == null);
        if (notificationId is { } id) unread = unread.Where(n => n.Id == id);
        await unread.ExecuteUpdateAsync(s => s.SetProperty(n => n.ReadAt, DateTime.UtcNow), cancellationToken);
    }

    public async Task<IReadOnlyList<JbNotifySettingDto>> SettingsAsync(JbViewer viewer, CancellationToken cancellationToken = default)
    {
        var saved = await _context.JbNotifySettings.AsNoTracking()
            .Where(s => s.PersonId == viewer.PersonId)
            .ToDictionaryAsync(s => s.Kind, cancellationToken);
        return Enum.GetValues<JbNotificationKind>()
            .Select(k => saved.TryGetValue(k, out var s)
                ? new JbNotifySettingDto(k, s.Bell, s.Email)
                : new JbNotifySettingDto(k, JbNotifyDefaults.Bell(k), JbNotifyDefaults.Email(k)))
            .ToList();
    }

    public async Task<IReadOnlyList<JbNotifySettingDto>> SaveSettingsAsync(JbViewer viewer, IReadOnlyList<JbNotifySettingDto> settings, CancellationToken cancellationToken = default)
    {
        if (settings.Any(s => !Enum.IsDefined(s.Kind))) throw new JbValidationException("That setting isn't valid");
        var saved = await _context.JbNotifySettings.Where(s => s.PersonId == viewer.PersonId).ToListAsync(cancellationToken);
        foreach (var setting in settings.DistinctBy(s => s.Kind))
        {
            var row = saved.FirstOrDefault(s => s.Kind == setting.Kind);
            if (row is null) _context.JbNotifySettings.Add(row = new JbNotifySetting { PersonId = viewer.PersonId, Kind = setting.Kind });
            row.Bell = setting.Bell;
            row.Email = setting.Email;
        }
        await _context.SaveChangesAsync(cancellationToken);
        return await SettingsAsync(viewer, cancellationToken);
    }
}
