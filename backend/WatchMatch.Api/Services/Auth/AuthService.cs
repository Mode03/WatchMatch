using Microsoft.AspNetCore.Identity;
using WatchMatch.Api.DTOs.Auth;
using WatchMatch.Api.Entities;
using WatchMatch.Api.Exceptions;
using WatchMatch.Api.Services.CurrentUser;

namespace WatchMatch.Api.Services.Auth;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly ICurrentUserService _currentUserService;

    public AuthService(UserManager<ApplicationUser> userManager, ITokenService tokenService, ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _currentUserService = currentUserService;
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

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);

        if (!passwordValid)
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        var token = _tokenService.GenerateToken(user);

        return new AuthResponse
        {
            AccessToken = token,
            User = new UserResponse 
            {
                Id = user.Id,
                DisplayName = user.DisplayName,
                Email = user.Email
            }
        };
    }

    public async Task<UserResponse> GetCurrentUserAsync(CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();

        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user == null)
        {
            throw new UnauthorizedException("User is not authenticated.");
        }

        return new UserResponse
        {
            Id = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email
        };
    }
}
