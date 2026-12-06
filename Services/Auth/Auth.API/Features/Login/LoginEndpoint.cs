using Auth.Application;
using Auth.Domain.Users;
using Blocks.AspNetCore.Extensions;
using Blocks.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Auth.API.Features.Login;

[AllowAnonymous]
[HttpPost("login")]
public class LoginEndpoint(UserManager<User> userManager, SignInManager<User> signInManager, TokenFactory tokenFactory) : Endpoint<LoginCommand, LoginResponse>
{
    public override async Task HandleAsync(LoginCommand req, CancellationToken ct)
    {
        var user = await userManager.FindByEmailAsync(req.Email);

        if (user is null)
            throw new BadRequestException("Invalid email or password.");

        var result = await signInManager.CheckPasswordSignInAsync(user, req.Password, false);

        if (!result.Succeeded)
            throw new BadRequestException("Invalid email or password.");

        var userRoles = await userManager.GetRolesAsync(user);

        var token = tokenFactory.GenerateJwtToken(user.Id.ToString(), user.FullName, user.Email!, userRoles, Array.Empty<Claim>());

        var refreshToken = tokenFactory.GenerateRefreshToken(HttpContext.GetLocalIpAddress());
        user.AddRefreshToken(refreshToken);

        await userManager.UpdateAsync(user);

        await Send.OkAsync(new LoginResponse(user.Email!, token, refreshToken.Token), ct);
    }
}
