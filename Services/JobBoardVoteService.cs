using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;
using Panwar.Api.Models.DTOs;

namespace Panwar.Api.Services;

public class JobBoardVoteService : IJobBoardVoteService
{
    private const int MaxCommentLength = 1000;
    private static readonly string[] Choices = ["D", "9", "9g", "g9", "m6", "m9", "r3", "r10"];

    private readonly AppDbContext _context;

    public JobBoardVoteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<JobBoardVoteResponse> GetAsync(Guid userId, bool includeAll, CancellationToken cancellationToken = default)
    {
        var votes = await _context.JobBoardStyleVotes
            .Where(v => includeAll || v.UserId == userId)
            .OrderByDescending(v => v.UpdatedAt)
            .Select(v => new { v.UserId, Dto = new JobBoardVoteDto(v.Choice, v.Comment, v.User.Name ?? v.User.Email, v.UpdatedAt) })
            .ToListAsync(cancellationToken);

        var mine = votes.FirstOrDefault(v => v.UserId == userId)?.Dto;
        return new JobBoardVoteResponse(mine, includeAll ? votes.Select(v => v.Dto).ToList() : null);
    }

    public async Task<JobBoardVoteDto> SaveAsync(Guid userId, JobBoardVoteWriteRequest data, CancellationToken cancellationToken = default)
    {
        if (!Choices.Contains(data.Choice))
            throw new JobBoardVoteValidationException("Pick one of the shortlisted styles");

        var comment = string.IsNullOrWhiteSpace(data.Comment) ? null : data.Comment.Trim();
        if (comment is { Length: > MaxCommentLength })
            throw new JobBoardVoteValidationException($"Comment must be {MaxCommentLength} characters or fewer");

        var vote = await _context.JobBoardStyleVotes.Include(v => v.User).FirstOrDefaultAsync(v => v.UserId == userId, cancellationToken);
        if (vote is null)
        {
            vote = new JobBoardStyleVote { UserId = userId, Choice = data.Choice };
            _context.JobBoardStyleVotes.Add(vote);
        }

        vote.Choice = data.Choice;
        vote.Comment = comment;
        vote.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        var user = vote.User ?? await _context.Users.FirstAsync(u => u.Id == userId, cancellationToken);
        return new JobBoardVoteDto(vote.Choice, vote.Comment, user.Name ?? user.Email, vote.UpdatedAt);
    }
}
