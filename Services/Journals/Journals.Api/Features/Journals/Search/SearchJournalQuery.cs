using FluentValidation;
using Journals.Api.Features._Shared;

namespace Journals.Api.Features.Journals.Search;

public record SearchJournalQuery(string? Search, int Page = 1, int PageSize = 20);

public record SearchJournalResponse(int Page, int PageSize, int TotalCount, IEnumerable<JournalDto> Items);

public class SearchJournalQueryValidator : AbstractValidator<SearchJournalQuery>
{
    public SearchJournalQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(5, 100);
    }
}
