using ProtoBuf;
using ProtoBuf.Grpc;
using System.ServiceModel;

namespace Articles.Grpc.Contracts.Journals;

[ProtoContract]
public class IsEditorAssignedToJournalRequest
{
    [ProtoMember(1)]
    public int JournalId { get; set; }
    [ProtoMember(2)]
    public int UserId { get; set; }
}

[ProtoContract]
public class GetJournalResponse
{
    [ProtoMember(1)]
    public bool IsAssigned { get; set; } = default!;
}

[ServiceContract]
public interface IJournalService
{
    [OperationContract]
    ValueTask<GetJournalResponse> IsEditorAssignedToJournalAsync(IsEditorAssignedToJournalRequest request, CallContext context = default);
}
