using Submission.Application.Features.Shared;
using Submission.Domain.Enums;

namespace Submission.Application.Features.ApproveArticle;

public record ApproveArticleCommand : ArticleCommand
{
    public override ArticleActionType ActionType => ArticleActionType.ApproveDraft;
}

public class ApproveArticleCommandValidator : ArticleCommandValidator<ApproveArticleCommand>;
