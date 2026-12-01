using System;
using Microsoft.AspNetCore.Identity;
using TaskManager.Application.Authentication;
using TaskManager.Infrastructure.identity;

namespace TaskManager.Infrastructure.Authentication;

public class AuthenticationService : IAuthenticationService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthenticationService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<AuthenticationResult> RegisterAsync(
       RegisterRequest request,
       CancellationToken cancellationToken = default)
    {
        var user = new ApplicationUser
        {
            UserName = request.UserName,
            Email = request.Email
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            return new AuthenticationResult(
                false,
                null,
                result.Errors.Select(error => error.Description)
            );
        }

        return new AuthenticationResult(
            true,
            user.Id,
            Array.Empty<string>()
        );
    }

    public async Task<AuthenticationResult> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is null)
        {
            return new AuthenticationResult(
                false,
                null,
                new[] { "Invalid email or password." }
            );
        }

        var passwordIsValid = await _userManager.CheckPasswordAsync(
        user,
        request.Password
    );


        if (!passwordIsValid)
        {
            return new AuthenticationResult(
                false,
                null,
                new[] { "Invalid email or password." }
            );
        }

        return new AuthenticationResult(
            true,
            user.Id,
            Array.Empty<string>()
        );

    }
}
