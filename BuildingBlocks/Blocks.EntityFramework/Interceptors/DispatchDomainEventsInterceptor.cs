using MediatR;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Blocks.EntityFrameworkCore.Interceptors;

public class DispatchDomainEventsInterceptor(IMediator mediator) : SaveChangesInterceptor
{

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        var results = await base.SavedChangesAsync(eventData, result, cancellationToken);

        if (eventData.Context is not null)
            await mediator.DispatchDomainEventsAsync(eventData.Context, cancellationToken);
        return results;
    }
}
