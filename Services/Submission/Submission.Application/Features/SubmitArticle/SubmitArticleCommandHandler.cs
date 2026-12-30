using Blocks.EntityFrameworkCore;

namespace Submission.Application.Features.SubmitArticle;

public class SubmitArticleCommandHandler(ArticleRepository articleRepository, ArticleStateMachinefactory stateMachinefactory) : IRequestHandler<SubmitArticleCommand, IdResponse>
{
    public async Task<IdResponse> Handle(SubmitArticleCommand command, CancellationToken cancellationToken)
    {
        var article = await articleRepository.FindByIdOrThrowExceptionAsync(command.ArticleId, cancellationToken);

        article.Submit(command, stateMachinefactory);

        await articleRepository.SaveChangesAsync(cancellationToken);

        return new IdResponse(article.Id);
    }
}
