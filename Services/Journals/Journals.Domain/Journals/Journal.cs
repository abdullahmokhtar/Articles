using Blocks.Redis;
using Redis.OM.Modeling;

namespace Journals.Domain.Journals;

[Document(StorageType = StorageType.Json)]
public class Journal : Entity
{
    [Searchable]
    public required string Name { get; set; }
    [Indexed]
    public required string Abbreviation { get; set; }
    [Searchable]
    public required string Description { get; set; }
    [Indexed]
    public required string ISSN { get; set; }
    public int ChiefEditorId { get; init; }

    [Indexed(JsonPath = "$.Name")]
    public List<Section> Sections { get; set; } = [];
}
