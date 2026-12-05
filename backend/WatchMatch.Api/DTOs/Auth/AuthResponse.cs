namespace WatchMatch.Api.DTOs.Auth;

public class AuthResponse
{
    public required string AccessToken { get; set; }
    public required UserResponse User { get; set; }
}
