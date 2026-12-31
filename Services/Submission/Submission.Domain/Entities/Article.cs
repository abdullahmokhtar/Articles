namespace Submission.Domain.Entities;

public partial class Article : AggregateEntity
{
    public required string Title { get; set; }
    public required string Scope { get; set; }
    public required ArticleType Type { get; set; }
    public ArticleStage Stage { get; internal set; }
    public int JournalId { get; init; }
    public int SubmittedById { get; set; }
    public DateTime SubmittedOn { get; set; }
    public required Journal Journal { get; init; }

    private List<Asset> _assets = new();
    public IReadOnlyCollection<Asset> Assets => _assets.AsReadOnly();

    public List<ArticleActor> Actors { get; set; } = [];
}
