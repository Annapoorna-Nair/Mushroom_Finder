using System.Text.Json.Serialization;

namespace Mushroom_Finder.Models.External;

public sealed class GbifSpeciesResponse
{
    [JsonPropertyName("results")]
    public List<GbifSpeciesItem> Results { get; set; } = [];
}

public sealed class GbifSpeciesItem
{
    [JsonPropertyName("scientificName")]
    public string? ScientificName { get; set; }

    [JsonPropertyName("vernacularName")]
    public string? VernacularName { get; set; }

    [JsonPropertyName("family")]
    public string? Family { get; set; }

    [JsonPropertyName("genus")]
    public string? Genus { get; set; }

    [JsonPropertyName("kingdom")]
    public string? Kingdom { get; set; }
}