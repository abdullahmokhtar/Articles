using Blocks.Core.Mapster;
using Blocks.MediatR.Behaviours;
using Microsoft.Extensions.DependencyInjection;
using Submission.Application.Features.CreateArticle;
using System.Reflection;

namespace Submission.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services
            .AddMapsterConfigFromCurrentAssembly()
            .AddValidatorsFromAssemblyContaining<CreateAtricleCommandValidator>()
            .AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            cfg.AddOpenBehavior(typeof(SetUserIdBehavior<,>));
        });
        return services;
    }
}
