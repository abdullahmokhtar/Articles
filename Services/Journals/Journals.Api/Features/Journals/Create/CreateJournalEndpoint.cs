using Articles.Abstractions;
using Articles.Abstractions.Enums;
using Blocks.Exceptions;
using Blocks.Redis;
using FastEndpoints;
using Journals.Domain.Journals;
using Journals.Domain.Journals.Events;
using Mapster;
using Microsoft.AspNetCore.Authorization;

namespace Journals.Api.Features.Journals.Create;

[Authorize(Roles = Role.EOF)]
[HttpPost("journals")]
[Tags("Journals")]
public class CreateJournalEndpoint(Repository<Journal> _journalsRepository, Repository<Editor> _editorsRepository) : Endpoint<CreateJournalCommand, IdResponse>
{
    public override async Task HandleAsync(CreateJournalCommand command, CancellationToken ct)
    {
        if (_journalsRepository.Collection.Any(e => e.Name == command.Name || e.Abbreviation == command.Abbreviation))
            throw new BadRequestException("Journal with the same name or abbreviation already exists.");

        if (!_editorsRepository.Collection.Any(e => e.Id == command.ChiefEditorId))
        {
        }

        var journal = command.Adapt<Journal>();

        await _journalsRepository.AddAsync(journal);

        await _journalsRepository.SaveAllAsync();

        await PublishAsync(new JournalCreated(journal));

        await Send.OkAsync(new IdResponse(journal.Id), ct);
    }
}
