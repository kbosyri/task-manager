using System;
using Microsoft.AspNetCore.Identity;
using TaskManager.Application.Authentication;
using TaskManager.Infrastructure.identity;

namespace TaskManager.Infrastructure.Authentication;

public class AuthenticationService: IAuthenticationService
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
}
