namespace WatchMatch.Api.DTOs.Auth;

public class UserResponse
{
    public required Guid Id { get; set; }
    public required string DisplayName { get; set; }
    public required string Email { get; set; }
}
