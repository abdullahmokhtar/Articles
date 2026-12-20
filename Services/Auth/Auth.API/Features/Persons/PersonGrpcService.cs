using Auth.Grpc;
using Auth.Persistence.Repositories;
using Blocks.Core;
using Mapster;
using ProtoBuf.Grpc;

namespace Auth.API.Features.Persons;

public class PersonGrpcService(PersonRepository personRepository, GrpcTypeAdapterConfig typeAdapterConfig) : IPersonService
{
    public async ValueTask<GetPersonResponse> GetPersonByUserIdAsync(GetPersonbyUserIdRequest request, CallContext context = default)
    {
        var person = Guard.NotFound(await personRepository.GetByUserIdAsync(request.UserId, context.CancellationToken));

        return new GetPersonResponse
        {
            PersonInfo = person.Adapt<PersonInfo>(typeAdapterConfig),
        };
    }
}
