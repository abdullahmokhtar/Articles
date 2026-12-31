using Articles.Abstractions;
using Blocks.Domain;
using Submission.Domain.Enums;
using Submission.Domain.Events;

namespace Submission.Domain.Entities;

public partial class Article
{
    public void AssignAuthor(Author author, HashSet<ContributionArea> contributionAreas, bool isCorrespondingAuthor)
    {
        var role = isCorrespondingAuthor ? UserRoleType.CORAUT : UserRoleType.AUT;

        if (Actors.Any(a => a.PersonId == author.Id && a.Role == role))
            throw new DomainException($"Author {author.Email} is already assigned to this article.");

        var articleAuthor = new ArticleAuthor
        {
            ContributionAreas = contributionAreas,
            Person = author,
            Role = role,
        };
        Actors.Add(articleAuthor);
    }

    public Asset CreateAsset(AssetTypeDefination type)
    {
        var assetCount = _assets.Count(e => e.Type == type.Id);

        if (type.MaxAssetCount > assetCount - 1)
            throw new DomainException($"Asset type {type.Name} has reached its maximum count of {type.MaxAssetCount} for this article.");

        var asset = Asset.Create(this, type);
        _assets.Add(asset);

        return asset;
    }

    public void Submit(IArticleAction<ArticleActionType> action, ArticleStateMachinefactory stateMachinefactory)
    {
        SubmittedById = action.CreatedBy;
        SubmittedOn = action.CreatedOn;

        SetStage(ArticleStage.Submitted, action, stateMachinefactory);
    }

    public void Approve(Person person, IArticleAction<ArticleActionType> action, ArticleStateMachinefactory stateMachinefactory)
    {
        Actors.Add(new ArticleActor
        {
            Person = person,
            Role = UserRoleType.REVED,
        });

        SetStage(ArticleStage.Approved, action, stateMachinefactory);
        AddDomainEvent(new ArticleApproved(this));
    }
}
