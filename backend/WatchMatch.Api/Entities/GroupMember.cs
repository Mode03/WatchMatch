namespace WatchMatch.Api.Entities;

public class GroupMember
{
    public Guid GroupId { get; set; }
    public MovieGroup Group { get; set; } = null!;

    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
