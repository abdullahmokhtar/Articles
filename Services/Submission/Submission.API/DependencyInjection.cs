using Articles.Grpc.Contracts.Journals;
using Auth.Grpc;
using Blocks.AspNetCore.Grpc;
using Blocks.Core;
using FileStorage.MongoGridFS;

namespace Submission.API;

public static class DependencyInjection
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddMemoryCache()
            .AddEndpointsApiExplorer()
            .AddSwaggerGen();

        services.AddMongoFileStorage(configuration);

        var grpcOptions = configuration.GetSectionByTypeName<GrpcServicesOptions>();

        services.AddCodeFirstGrpcClient<IPersonService>(grpcOptions, "Person");
        services.AddCodeFirstGrpcClient<IJournalService>(grpcOptions, "Journal");
        return services;
    }
}
