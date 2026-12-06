using WatchMatch.Api.DTOs.Auth;
using WatchMatch.Api.Entities;

namespace WatchMatch.Api.Mappings;

public static class UserMappings
{
    public static UserResponse ToResponse(this ApplicationUser user)
    {
        return new UserResponse
        {
            Id = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email!
        };
    }
}