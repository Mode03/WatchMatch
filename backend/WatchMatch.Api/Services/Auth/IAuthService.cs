using WatchMatch.Api.DTOs.Auth;

namespace WatchMatch.Api.Services.Auth;

public interface IAuthService
{
    public Task<UserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
    public Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    public Task<UserResponse> GetCurrentUserAsync(CancellationToken cancellationToken);
}
