using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.Enums;

namespace Panwar.Api.Services.JobBoard;

public interface IJbActivityLog
{
    void Add(JbViewer viewer, JbCard card, JbActivityKind kind, string text);
}

public class JbActivityLog : IJbActivityLog
{
    private readonly AppDbContext _context;

    public JbActivityLog(AppDbContext context)
    {
        _context = context;
    }

    public void Add(JbViewer viewer, JbCard card, JbActivityKind kind, string text)
        => _context.JbActivities.Add(new JbActivity
        {
            Id = Guid.NewGuid(),
            At = DateTime.UtcNow,
            PersonId = viewer.PersonId,
            Kind = kind,
            CardId = card.Id,
            CardLabel = JbCardLabel.Of(card),
            Text = text
        });
}

public static class JbCardLabel
{
    public static string Of(JbCard card) => string.IsNullOrEmpty(card.Code) ? card.Title : $"{card.Code} | {card.Title}";
}
