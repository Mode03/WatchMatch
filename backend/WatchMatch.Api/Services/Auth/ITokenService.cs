using WatchMatch.Api.Entities;

namespace WatchMatch.Api.Services.Auth;

public interface ITokenService
{
    public string GenerateToken(ApplicationUser user);
}
