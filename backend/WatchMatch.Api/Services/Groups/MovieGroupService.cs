using WatchMatch.Api.Data;
using WatchMatch.Api.DTOs.Groups;
using WatchMatch.Api.Entities;
using WatchMatch.Api.Services.CurrentUser;

namespace WatchMatch.Api.Services.Groups;

public class MovieGroupService : IMovieGroupService
{
    private readonly AppDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public MovieGroupService(AppDbContext appDbContext, ICurrentUserService currentUserService)
    {
        _dbContext = appDbContext;
        _currentUserService = currentUserService;
    }

    public async Task<GroupResponse> CreateAsync(CreateGroupRequest request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();

        var movieGroup = new MovieGroup
        {
            Name = request.Name,
            CreatedById = userId,
        };

        var groupMember = new GroupMember
        {
           UserId = userId,
        };

        movieGroup.Members.Add(groupMember);

        _dbContext.MovieGroups.Add(movieGroup);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new GroupResponse
        {
            Id = movieGroup.Id,
            Name = movieGroup.Name,
            CreatedById = movieGroup.CreatedById,
            CreatedAt = movieGroup.CreatedAt,
            MemberCount = movieGroup.Members.Count
        };
    }
}
