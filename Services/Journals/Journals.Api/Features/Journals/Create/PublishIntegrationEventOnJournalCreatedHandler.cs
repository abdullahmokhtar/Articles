using Articles.Integration.Contracts.Journals;
using Articles.Integration.Contracts.Journals.Dtos;
using Blocks.Redis;
using FastEndpoints;
using Journals.Domain.Journals;
using Journals.Domain.Journals.Events;
using Mapster;
using MassTransit;

namespace Journals.Api.Features.Journals.Create;

public class PublishIntegrationEventOnJournalCreatedHandler(Repository<Journal> _journalRepository, IPublishEndpoint _publishEndpoint)
        : IEventHandler<JournalCreated>
{
    public async Task HandleAsync(JournalCreated notification, CancellationToken ct)
    {
        var journal = await _journalRepository.GetByIdAsync(notification.Journal.Id);

        var journalDto = journal.Adapt<JournalDto>();

        await _publishEndpoint.Publish(new JournalCreatedEvent(journalDto), ct);
    }
}