using Articles.Abstractions.Events;
using Articles.Abstractions.Events.Dtos;
using Mapster;
using MassTransit;
using Submission.Domain.Events;

namespace Submission.Application.Features.ApproveArticle;

public class PublishArticleApprovedEventHandler(ArticleRepository articleRepository, IPublishEndpoint publishEndpoint) : INotificationHandler<ArticleApproved>
{
    public async Task Handle(ArticleApproved notification, CancellationToken cancellationToken)
    {
        var article = await articleRepository.GetByIdAsync(notification.Article.Id, cancellationToken);

        var articleDto = article.Adapt<ArticleDto>();

        await publishEndpoint.Publish(new ArticleApprovedForReviewEvent(articleDto), cancellationToken);
    }
}
