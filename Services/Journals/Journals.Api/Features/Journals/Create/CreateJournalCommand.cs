using FastEndpoints;
using FluentValidation;

namespace Journals.Api.Features.Journals.Create;

public record CreateJournalCommand(string Name, string Abbreviation, string Description, string ISSN, int ChiefEditorId) { }

public class CreateJournalCommandValidator : Validator<CreateJournalCommand>
{
    public CreateJournalCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Abbreviation).NotEmpty();
        RuleFor(x => x.Description).MaximumLength(500);
        RuleFor(x => x.ISSN).NotEmpty().Matches(@"^\d{4}-\d{3}[\dX]$").WithMessage("ISSN must be in the format XXXX-XXXX.");
        RuleFor(x => x.ChiefEditorId).GreaterThan(0);
    }
}
