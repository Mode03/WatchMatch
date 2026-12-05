using Microsoft.AspNetCore.Identity;
using WatchMatch.Api.DTOs.Auth;
using WatchMatch.Api.Entities;
using WatchMatch.Api.Exceptions;

namespace WatchMatch.Api.Services.Auth;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<UserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser != null)
        {
            throw new ConflictException("A user with this email already exists.");
        }

        var user = new ApplicationUser
        {
            DisplayName = request.DisplayName,
            Email = request.Email,
            UserName = request.Email
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(" ", result.Errors.Select(e => e.Description));
            throw new BadRequestException(errors);
        }

        return new UserResponse
        { 
            Id = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email
        };
    }
}
