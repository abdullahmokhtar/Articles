using Journals.Domain.Journals.Enums;

namespace Journals.Api.Features._Shared;

public record EditorDto(
        int Id,
        string FullName,
        string Affiliation)
{
    public EditorRole Role { get; set; }
}