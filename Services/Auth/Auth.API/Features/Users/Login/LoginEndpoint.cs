using Auth.Application;
using Auth.Domain.Users;
using Auth.Persistence.Repositories;
using Blocks.AspNetCore.Extensions;
using Blocks.Core;
using Blocks.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Auth.API.Features.Users.Login;

[AllowAnonymous]
[HttpPost("login")]
public class LoginEndpoint(PersonRepository personRepository, UserManager<User> userManager, SignInManager<User> signInManager, TokenFactory tokenFactory) : Endpoint<LoginCommand, LoginResponse>
{
    public override async Task HandleAsync(LoginCommand req, CancellationToken ct)
    {
        var person = Guard.NotFound(await personRepository.GetByEmailAsync(req.Email, ct));

        var user = Guard.NotFound(person.User);

        var result = await signInManager.CheckPasswordSignInAsync(user, req.Password, false);

        if (!result.Succeeded)
            throw new BadRequestException("Invalid email or password.");

        var userRoles = await userManager.GetRolesAsync(user);

        var token = tokenFactory.GenerateJwtToken(user.Id.ToString(), user.Person.FullName, user.Email!, userRoles, Array.Empty<Claim>());

        var refreshToken = tokenFactory.GenerateRefreshToken(HttpContext.GetLocalIpAddress());
        user.AddRefreshToken(refreshToken);

        await userManager.UpdateAsync(user);

        await Send.OkAsync(new LoginResponse(user.Email!, token, refreshToken.Token), ct);
    }
}
