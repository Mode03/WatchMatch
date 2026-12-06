using Microsoft.EntityFrameworkCore;
using WatchMatch.Api.Data;
using WatchMatch.Api.DTOs.Groups;
using WatchMatch.Api.Entities;
using WatchMatch.Api.Exceptions;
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

    public async Task<GroupResponse> GetByIdAsync(Guid groupId, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();

        var group = await _dbContext.MovieGroups
            .Where(g => g.Id == groupId)
            .Select(g => new
            {
                g.Id,
                g.Name,
                g.CreatedById,
                g.CreatedAt,
                MemberCount = g.Members.Count,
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

        return new GroupResponse
        {
            Id = group.Id,
            Name = group.Name,
            CreatedById = group.CreatedById,
            CreatedAt = group.CreatedAt,
            MemberCount = group.MemberCount
        };
    }

    public async Task<List<GroupResponse>> GetMyGroupsAsync(CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();

        return await _dbContext.MovieGroups
            .AsNoTracking()
            .Where(g => g.Members.Any(member => member.UserId == userId))
            .OrderByDescending(g => g.CreatedAt)
            .Select(g => new GroupResponse
            {
                Id = g.Id,
                Name = g.Name,
                CreatedById = g.CreatedById,
                CreatedAt = g.CreatedAt,
                MemberCount = g.Members.Count
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<GroupResponse> UpdateAsync(Guid groupId, UpdateGroupRequest request, CancellationToken cancellationToken)
    {
        var group = await GetOwnedGroupAsync(groupId, cancellationToken);

        group.Name = request.Name;
        await _dbContext.SaveChangesAsync(cancellationToken);

        var memberCount = await _dbContext.GroupMembers
            .CountAsync(m => m.GroupId == groupId, cancellationToken);

        return new GroupResponse
        {
            Id = group.Id,
            Name = group.Name,
            CreatedById = group.CreatedById,
            CreatedAt = group.CreatedAt,
            MemberCount = memberCount
        };
    }

    public async Task DeleteAsync(Guid groupId, CancellationToken cancellationToken)
    {
        var group = await GetOwnedGroupAsync(groupId, cancellationToken);

        _dbContext.MovieGroups.Remove(group);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
    
    private async Task<MovieGroup> GetOwnedGroupAsync(Guid groupId, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();

        var group = await _dbContext.MovieGroups
            .FirstOrDefaultAsync(g => g.Id == groupId, cancellationToken);

        if (group == null)
        {
            throw new NotFoundException("Group was not found.");
        }

        var userIsOwner = group.CreatedById == userId;

        if (!userIsOwner)
        {
            throw new ForbiddenException("You are not an owner of this group.");
        }

        return group;
    }

    public async Task<List<GroupMemberResponse>> GetMembersAsync(Guid groupId, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();

        var group = await _dbContext.MovieGroups
            .Where(g => g.Id == groupId)
            .Select(g => new
            {
                g.CreatedById,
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

        return await _dbContext.GroupMembers
            .Where(m => m.GroupId == groupId)
            .OrderByDescending(m => m.UserId == group.CreatedById)
            .ThenBy(m => m.JoinedAt)
            .Select(m => new GroupMemberResponse
            {
                UserId = m.UserId,
                DisplayName = m.User.DisplayName,
                JoinedAt = m.JoinedAt,
                IsOwner = m.UserId == group.CreatedById
            })
            .ToListAsync(cancellationToken);

    }
}
