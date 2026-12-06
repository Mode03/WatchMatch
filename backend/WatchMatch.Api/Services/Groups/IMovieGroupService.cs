using WatchMatch.Api.DTOs.Groups;

namespace WatchMatch.Api.Services.Groups;

public interface IMovieGroupService
{
    Task<GroupResponse> CreateAsync(CreateGroupRequest request, CancellationToken cancellationToken);
    Task<GroupResponse> GetByIdAsync(Guid groupId, CancellationToken cancellationToken);
    Task<List<GroupResponse>> GetMyGroupsAsync(CancellationToken cancellationToken);
    Task<GroupResponse> UpdateAsync(Guid groupId, UpdateGroupRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid groupId, CancellationToken cancellationToken);
    Task<List<GroupMemberResponse>> GetMembersAsync(Guid groupId, CancellationToken cancellationToken);
    Task<GroupMemberResponse> AddMemberAsync(Guid groupId, AddGroupMemberRequest request, CancellationToken cancellationToken);
    Task RemoveMemberAsync(Guid groupId, Guid userId, CancellationToken cancellationToken);
    Task LeaveAsync(Guid groupId, CancellationToken cancellationToken);
}
