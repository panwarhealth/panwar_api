using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;

namespace Panwar.Api.Services.Timesheets;

public interface ITsPersonDirectory
{
    Task<TsPerson> EnsureAsync(string email, string? name, CancellationToken cancellationToken = default);
}

public class TsPersonDirectory : ITsPersonDirectory
{
    private readonly AppDbContext _context;

    public TsPersonDirectory(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TsPerson> EnsureAsync(string email, string? name, CancellationToken cancellationToken = default)
    {
        var address = email.Trim().ToLowerInvariant();
        var existing = await _context.TsPeople.FirstOrDefaultAsync(p => p.Email == address, cancellationToken);
        if (existing is not null) return existing;

        var parts = (string.IsNullOrWhiteSpace(name) ? address.Split('@')[0] : name).Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        var person = new TsPerson
        {
            Id = Guid.NewGuid(),
            FirstName = parts.ElementAtOrDefault(0) ?? address,
            LastName = parts.ElementAtOrDefault(1) ?? "",
            Email = address,
            DayHours = TsCalendar.StandardWeek(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _context.TsPeople.Add(person);
        await _context.SaveChangesAsync(cancellationToken);
        return person;
    }
}
