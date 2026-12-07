using Microsoft.EntityFrameworkCore;
using WatchMatch.Api.Data;
using WatchMatch.Api.DTOs.MovieNights;
using WatchMatch.Api.Entities;
using WatchMatch.Api.Exceptions;
using WatchMatch.Api.Services.CurrentUser;

namespace WatchMatch.Api.Services.MovieNights;

public class MovieNightService : IMovieNightService
{
    private readonly AppDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public MovieNightService(AppDbContext dbContext, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public async Task<MovieNightResponse> CreateAsync(Guid groupId, CreateMovieNightRequest request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();

        var group = await _dbContext.MovieGroups
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == groupId ,cancellationToken);

        if (group == null)
        {
            throw new NotFoundException("Group was not found.");
        }

        var userIsOwner = group.CreatedById == userId;

        if (!userIsOwner)
        {
            throw new ForbiddenException("You are not an owner of this group.");
        }

        var movieNight = new MovieNight
        {
            GroupId = group.Id,
            Title = request.Title
        };

        _dbContext.MovieNights.Add(movieNight);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new MovieNightResponse
        {
            Id = movieNight.Id,
            GroupId = movieNight.GroupId,
            Title = movieNight.Title,
            Status = movieNight.Status,
            SelectedMovieCandidateId = null,
            CreatedAt = movieNight.CreatedAt,
            CandidateCount = 0
        };
    }

    public async Task<MovieNightResponse> GetByIdAsync(Guid movieNightId, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();

        var movieNight = await _dbContext.MovieNights
            .Where(mn => mn.Id == movieNightId)
            .Select(mn => new
            {
                mn.Id,
                mn.GroupId,
                mn.Title,
                mn.Status,
                mn.CreatedAt,
                mn.SelectedMovieCandidateId,
                CandidateCount = mn.Candidates.Count,
                UserIsMember = mn.Group.Members.Any(m => m.UserId == userId)
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (movieNight == null)
        {
            throw new NotFoundException("Movie night was not found.");
        }

        if (!movieNight.UserIsMember)
        {
            throw new ForbiddenException("You are not a member of this group.");
        }

        return new MovieNightResponse
        {
            Id = movieNight.Id,
            GroupId = movieNight.GroupId,
            Title = movieNight.Title,
            Status = movieNight.Status,
            CreatedAt = movieNight.CreatedAt,
            SelectedMovieCandidateId = movieNight.SelectedMovieCandidateId,
            CandidateCount = movieNight.CandidateCount
        };
    }

    public async Task<List<MovieNightResponse>> GetByGroupIdAsync(Guid groupId, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();

        var group = await _dbContext.MovieGroups
            .Where(g => g.Id == groupId)
            .Select(g => new
            {
                UserIsMember = g.Members.Any(m => m.UserId == userId)
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (group == null)
        {
            throw new NotFoundException("Group was not found.");
        }

        if (!group.UserIsMember)
        {
            throw new ForbiddenException("You are not a member of this group.");
        }

        return await _dbContext.MovieNights
            .Where(mn => mn.GroupId == groupId)
            .OrderByDescending(mn => mn.CreatedAt)
            .Select(mn => new MovieNightResponse
            {
                Id = mn.Id,
                GroupId = mn.GroupId,
                Title = mn.Title,
                Status = mn.Status,
                CreatedAt = mn.CreatedAt,
                SelectedMovieCandidateId = mn.SelectedMovieCandidateId,
                CandidateCount = mn.Candidates.Count
            })
            .ToListAsync(cancellationToken);
    }
}
