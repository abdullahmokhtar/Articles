using Articles.Security;
using Auth.Domain.Users;
using Blocks.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Auth.API.Features.Login;

[HttpPost("login")]
public class LoginEndpoint(UserManager<User> userManager, SignInManager<User> signInManager, IOptions<JWTOptions> jwtOptions) : Endpoint<LoginCommand, LoginResponse>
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

        var token = GenerateJwtToken(user.Id.ToString(), user.FullName, user.Email!, userRoles, Array.Empty<Claim>());

        return new LoginResponse(user.Email!, token, string.Empty);
    }

    private string GenerateJwtToken(string userId, string fullName, string email, IEnumerable<string> roles, IEnumerable<Claim> additionalClaims)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),

            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, fullName),
            new Claim(ClaimTypes.Email, email),
        }.Concat(roles.Select(role => new Claim(ClaimTypes.Role, role)))
         .Concat(additionalClaims);

        var jwtSettings = jwtOptions.Value;

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtSettings.Issuer,
            audience: jwtSettings.Audience,
            notBefore: DateTime.UtcNow,
            expires: jwtSettings.Expiration,
            claims: claims,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
