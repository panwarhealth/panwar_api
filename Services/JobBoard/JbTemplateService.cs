using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;
using Panwar.Api.Models.Enums;
using Panwar.Api.Services.Timesheets;

namespace Panwar.Api.Services.JobBoard;

public interface IJbTemplateService
{
    Task<IReadOnlyList<JbTemplateDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<JbTemplateDto?> SaveFromCardAsync(JbViewer viewer, Guid cardId, string name, CancellationToken cancellationToken = default);
    Task<JbStepResultDto?> ApplyAsync(JbViewer viewer, Guid cardId, JbApplyTemplateRequest data, CancellationToken cancellationToken = default);
    Task<JbTemplateDto> CreateAsync(JbViewer viewer, JbTemplateWriteRequest data, CancellationToken cancellationToken = default);
    Task<JbTemplateDto?> UpdateAsync(Guid templateId, JbTemplateWriteRequest data, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid templateId, CancellationToken cancellationToken = default);
}

public class JbTemplateService : IJbTemplateService
{
    private const int MaxName = 100;
    private const int MaxText = 2000;
    private const int MaxSteps = 300;
    private const int MaxGap = 260;

    private readonly AppDbContext _context;
    private readonly IJbCardFinder _cards;
    private readonly IJbChanges _changes;

    public JbTemplateService(AppDbContext context, IJbCardFinder cards, IJbChanges changes)
    {
        _context = context;
        _cards = cards;
        _changes = changes;
    }

    public async Task<IReadOnlyList<JbTemplateDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var templates = await _context.JbTemplates.AsNoTracking().Include(t => t.Steps).Include(t => t.CreatedBy)
            .OrderBy(t => t.Name).ToListAsync(cancellationToken);
        return templates.Select(t => ToDto(t, t.CreatedBy is null ? null : TsNames.Full(t.CreatedBy))).ToList();
    }

    public async Task<JbTemplateDto?> SaveFromCardAsync(JbViewer viewer, Guid cardId, string name, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return null;
        var steps = await _context.JbSteps.AsNoTracking().Where(s => s.CardId == cardId).OrderBy(s => s.SortOrder).ToListAsync(cancellationToken);
        if (steps.Count == 0) throw new JbValidationException("Add some steps before saving a template");

        var gaps = JbTemplateDates.Gaps(steps, await JbHolidays.DatesAsync(_context, cancellationToken));
        var template = new JbTemplate { Id = Guid.NewGuid(), Name = CleanName(name), CreatedAt = DateTime.UtcNow, CreatedById = viewer.PersonId };
        for (var i = 0; i < steps.Count; i++)
            template.Steps.Add(new JbTemplateStep { Id = Guid.NewGuid(), Text = steps[i].Text, GapDays = gaps[i], SortOrder = i });
        _context.JbTemplates.Add(template);
        await _changes.SaveAsync(cancellationToken);
        return ToDto(template, viewer.Name);
    }

    public async Task<JbStepResultDto?> ApplyAsync(JbViewer viewer, Guid cardId, JbApplyTemplateRequest data, CancellationToken cancellationToken = default)
    {
        var card = await _cards.FindAsync(viewer, cardId, cancellationToken);
        if (card is null) return null;
        var template = await _context.JbTemplates.AsNoTracking().Include(t => t.Steps).FirstOrDefaultAsync(t => t.Id == data.TemplateId, cancellationToken)
            ?? throw new JbValidationException("Pick a template");
        await _context.Entry(card).Collection(c => c.Steps).LoadAsync(cancellationToken);

        var source = template.Steps.OrderBy(s => s.SortOrder).ToList();
        var dates = JbTemplateDates.Fill(data.StartDate, source.Select(s => s.GapDays).ToList(), await JbHolidays.DatesAsync(_context, cancellationToken));
        var next = card.Steps.Count == 0 ? 0 : card.Steps.Max(s => s.SortOrder) + 1;
        for (var i = 0; i < source.Count; i++)
            card.Steps.Add(new JbStep { Id = Guid.NewGuid(), CardId = cardId, Text = source[i].Text, DueDate = dates[i], SortOrder = next + i });

        _changes.Add(viewer, card, JbActivityKind.Edited, $"added {source.Count} steps from the template {template.Name}");
        card.UpdatedAt = DateTime.UtcNow;
        await _changes.SaveAsync(cancellationToken);
        return new JbStepResultDto(card.Steps.OrderBy(s => s.SortOrder).Select(JbSteps.ToDto).ToList(), null, null);
    }

    public async Task<JbTemplateDto> CreateAsync(JbViewer viewer, JbTemplateWriteRequest data, CancellationToken cancellationToken = default)
    {
        var template = new JbTemplate { Id = Guid.NewGuid(), Name = "", CreatedAt = DateTime.UtcNow, CreatedById = viewer.PersonId };
        Apply(template, data);
        _context.JbTemplates.Add(template);
        await _changes.SaveAsync(cancellationToken);
        return ToDto(template, viewer.Name);
    }

    public async Task<JbTemplateDto?> UpdateAsync(Guid templateId, JbTemplateWriteRequest data, CancellationToken cancellationToken = default)
    {
        var template = await _context.JbTemplates.Include(t => t.Steps).Include(t => t.CreatedBy).FirstOrDefaultAsync(t => t.Id == templateId, cancellationToken);
        if (template is null) return null;
        _context.JbTemplateSteps.RemoveRange(template.Steps);
        template.Steps.Clear();
        Apply(template, data);
        await _changes.SaveAsync(cancellationToken);
        return ToDto(template, template.CreatedBy is null ? null : TsNames.Full(template.CreatedBy));
    }

    public async Task<bool> DeleteAsync(Guid templateId, CancellationToken cancellationToken = default)
        => await _context.JbTemplates.Where(t => t.Id == templateId).ExecuteDeleteAsync(cancellationToken) > 0;

    private static void Apply(JbTemplate template, JbTemplateWriteRequest data)
    {
        if (data.Steps.Count == 0 || data.Steps.Count > MaxSteps) throw new JbValidationException("A template needs at least one step");
        template.Name = CleanName(data.Name);
        for (var i = 0; i < data.Steps.Count; i++)
        {
            var text = data.Steps[i].Text.Trim();
            if (text.Length == 0) throw new JbValidationException($"Step {i + 1} needs some text");
            if (text.Length > MaxText) throw new JbValidationException($"Step {i + 1} can be up to {MaxText} characters");
            if (data.Steps[i].GapDays is < 0 or > MaxGap) throw new JbValidationException($"Step {i + 1} needs a gap of 0 to 260 working days");
            template.Steps.Add(new JbTemplateStep { Id = Guid.NewGuid(), Text = text, GapDays = i == 0 ? 0 : data.Steps[i].GapDays, SortOrder = i });
        }
    }

    private static string CleanName(string value)
    {
        var name = value.Trim();
        if (name.Length == 0 || name.Length > MaxName) throw new JbValidationException("Give the template a name");
        return name;
    }

    private static JbTemplateDto ToDto(JbTemplate t, string? savedBy)
        => new(t.Id, t.Name, savedBy, t.Steps.OrderBy(s => s.SortOrder).Select(s => new JbTemplateStepDto(s.Id, s.Text, s.GapDays)).ToList());
}
