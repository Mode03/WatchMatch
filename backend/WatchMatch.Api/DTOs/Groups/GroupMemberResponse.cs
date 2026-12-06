namespace WatchMatch.Api.DTOs.Groups;

public class GroupMemberResponse
{
    public required Guid UserId { get; set; }
    public required string DisplayName { get; set; }
    public required DateTime JoinedAt { get; set; }
    public required bool IsOwner { get; set; }
}
