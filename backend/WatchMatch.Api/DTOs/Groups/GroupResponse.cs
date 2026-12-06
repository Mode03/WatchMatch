namespace WatchMatch.Api.DTOs.Groups;

public class GroupResponse
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required Guid CreatedById { get; set; }
    public required DateTime CreatedAt { get; set; }
    public required int MemberCount { get; set; }
}
