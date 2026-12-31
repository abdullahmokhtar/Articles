using Blocks.Domain.Enities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Blocks.EntityFrameworkCore;

public static class MediatorExtensions
{
    public static async Task<int> DispatchDomainEventsAsync(this IMediator mediator, DbContext dbContext, CancellationToken cancellationToken = default)
    {
        var domainAggregates = dbContext.ChangeTracker.Entries<IAggregateEntity>();

        var domainEvents = domainAggregates.SelectMany(x => x.Entity.DomainEvents).ToList();

        domainAggregates.ToList().ForEach(entity => entity.Entity.ClearDomainEvents());

        foreach (var domainEvent in domainEvents)
            await mediator.Publish(domainEvent, cancellationToken);

        return domainEvents.Count;
    }
}
