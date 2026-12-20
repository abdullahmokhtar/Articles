using Articles.Security;
using Auth.API.Features.Persons;
using Auth.Domain.Roles;
using Auth.Domain.Users;
using Auth.Persistence.Data;
using Blocks.Core;
using EmailService.Smtp;
using FastEndpoints.Swagger;
using Microsoft.AspNetCore.Identity;
using ProtoBuf.Grpc.Server;
using System.IO.Compression;
using System.Security.Claims;

namespace Auth.API;

public static class DependenciesConfiguration
{
    public static IServiceCollection ConfigureApiOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAndValidationOptions<JWTOptions>(configuration);
        return services;
    }

    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddFastEndpoints()
            .SwaggerDocument()
            .AddJwtAuthentication(configuration)
            .AddJwtIdentity(configuration)
            .AddAuthorization();

        services.AddSmtpEmailService(configuration);

        services.AddSingleton<GrpcTypeAdapterConfig>();

        services.AddCodeFirstGrpc(options =>
        {
            options.ResponseCompressionLevel = CompressionLevel.Fastest;
            options.EnableDetailedErrors = true;
        });

        return services;
    }

    public static IServiceCollection AddJwtIdentity(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentityCore<User>(options =>
        {
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            options.Lockout.MaxFailedAccessAttempts = 5;
        })
            .AddRoles<Role>()
            .AddEntityFrameworkStores<AuthDbContext>()
            .AddSignInManager<SignInManager<User>>()
            .AddDefaultTokenProviders();

        services.Configure<IdentityOptions>(options =>
        {
            options.ClaimsIdentity.RoleClaimType = ClaimTypes.Role;
        });

        return services;
    }
}
