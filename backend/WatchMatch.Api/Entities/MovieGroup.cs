namespace WatchMatch.Api.Entities;

public class MovieGroup
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public Guid CreatedById { get; set; }
    public ApplicationUser CreatedBy { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<GroupMember> Members { get; set; } = new List<GroupMember>();

    public ICollection<MovieNight> MovieNights { get; set; } = new List<MovieNight>();
}
