namespace Articles.Integration.Contracts.Journals.Dtos;

public record JournalDto(
        int Id,
        string Name,
        string Abbreviation,
        int ChiefEditorUserId);