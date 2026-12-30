using Articles.Grpc.Contracts.Journals;
using Blocks.Redis;
using Journals.Domain.Journals;
using ProtoBuf.Grpc;

namespace Journals.Api.Features.Journals;

public class JournalGrpcService(Repository<Journal> _journalRepository) : IJournalService
{
    public async ValueTask<GetJournalResponse> IsEditorAssignedToJournalAsync(IsEditorAssignedToJournalRequest request, CallContext context = default)
    {
        var journal = await _journalRepository.GetByIdOrThrowAsync(request.JournalId);

        return new GetJournalResponse
        {
            IsAssigned = journal.ChiefEditorId == request.UserId
        };
    }
}
