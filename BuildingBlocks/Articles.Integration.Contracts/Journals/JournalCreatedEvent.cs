using Articles.Integration.Contracts.Journals.Dtos;

namespace Articles.Integration.Contracts.Journals;

public record JournalCreatedEvent(JournalDto Journal);