using WatchMatch.Api.Entities;

namespace WatchMatch.Api.Services.Auth;

public interface ITokenService
{
    string GenerateToken(ApplicationUser user);
}
