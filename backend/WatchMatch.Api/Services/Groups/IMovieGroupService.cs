using WatchMatch.Api.DTOs.Groups;

namespace WatchMatch.Api.Services.Groups;

public interface IMovieGroupService
{
    public Task<GroupResponse> CreateAsync(CreateGroupRequest request, CancellationToken cancellationToken);
    public Task<GroupResponse> GetByIdAsync(Guid groupId, CancellationToken cancellationToken);
    public Task<List<GroupResponse>> GetMyGroupsAsync(CancellationToken cancellationToken);
}
