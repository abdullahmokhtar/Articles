using Grpc.Net.Client;
using Microsoft.Extensions.DependencyInjection;
using ProtoBuf.Grpc.Client;

namespace Blocks.AspNetCore.Grpc;

public static class GrpcClientRegistarationExtension
{
    public static IServiceCollection AddCodeFirstGrpcClient<TClient>(this IServiceCollection services, GrpcServicesOptions grpcServicesOptions, string? serviceKey = null) where TClient : class
    {
        serviceKey ??= typeof(TClient).Name.Replace("Client", string.Empty).Replace("Service", string.Empty);

        if (string.IsNullOrWhiteSpace(serviceKey)
            || !grpcServicesOptions.Services.TryGetValue(serviceKey, out var serviceSettings))
        {
            throw new InvalidOperationException($"Missing GrpcService config for {typeof(TClient).Name}");
        }

        services.AddScoped(sp =>
        {
            var channel = GrpcChannel.ForAddress(serviceSettings.Url,
                new GrpcChannelOptions
                {
                    HttpHandler = new HttpClientHandler
                    {
#if DEBUG
                        ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
#endif
                    }
                });

            return channel.CreateGrpcService<TClient>();
        });

        return services;


    }
}
