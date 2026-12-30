using Articles.Grpc.Contracts.Journals;
using Auth.Grpc;
using Blocks.EntityFrameworkCore;
using Blocks.Exceptions;

namespace Submission.Application.Features.ApproveArticle;

public class ApproveArticleCommandHandler(ArticleRepository articleRepository, PersonRepository personRepository, IPersonService personService, IJournalService journalService) : IRequestHandler<ApproveArticleCommand, IdResponse>
{
    public async Task<IdResponse> Handle(ApproveArticleCommand command, CancellationToken cancellationToken)
    {
        var article = await articleRepository.FindByIdOrThrowExceptionAsync(command.ArticleId, cancellationToken);

        var result = await journalService.IsEditorAssignedToJournalAsync(new IsEditorAssignedToJournalRequest
        {
            JournalId = article.JournalId,
            UserId = command.CreatedBy
        }, cancellationToken);

        if (!result.IsAssigned)
            throw new BadRequestException($"Editor with user id {command.CreatedBy} is not assigned to journal {article.JournalId}.");

        Person editor = await GetOrCreatePersonByUserId(command.CreatedBy, cancellationToken);

        article.Approve(editor, command);
        return new IdResponse(article.Id);
    }

    private async Task<Person> GetOrCreatePersonByUserId(int userId, CancellationToken cancellationToken)
    {
        var editor = await personRepository.GetByUserIdAsync(userId, cancellationToken);

        if (editor is null)
        {
            var response = await personService.GetPersonByUserIdAsync(new GetPersonByUserIdRequest { UserId = userId }, cancellationToken);

            editor = Person.Create(response.PersonInfo);
            await personRepository.AddAsync(editor, cancellationToken);
        }

        return editor;
    }
}
