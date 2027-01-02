using Articles.Security;
using Auth.Grpc;
using Blocks.AspNetCore.Grpc;
using Blocks.Core;
using Blocks.Core.Mapster;
using FastEndpoints;
using Microsoft.AspNetCore.Http.Json;
using ProtoBuf.Grpc.Server;
using System.IO.Compression;
using System.Text.Json.Serialization;

namespace Journals.Api;

public static class DependencyInjection
{
    public static IServiceCollection ConfigureApiOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAndValidationOptions<JWTOptions>(configuration)
            .Configure<JsonOptions>(opt =>
            {
                opt.SerializerOptions.PropertyNameCaseInsensitive = true;
                opt.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        return services;
    }

    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddFastEndpoints()
            .AddEndpointsApiExplorer()
            .AddSwaggerDocument()
            .AddJwtAuthentication(configuration)
            .AddMapsterConfigFromCurrentAssembly()
            .AddAuthorization();

        var grpcOptions = configuration.GetSectionByTypeName<GrpcServicesOptions>();
        services.AddCodeFirstGrpcClient<IPersonService>(grpcOptions, "Person");

        services.AddCodeFirstGrpc(options =>
        {
            options.ResponseCompressionLevel = CompressionLevel.Fastest;
            options.EnableDetailedErrors = true;
        });
        return services;
    }
}
