using System.Text.Json.Serialization;

namespace Mushroom_Finder.Models
{
    public class MushroomSpecies
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("scientificName")]
        public string? ScientificName { get; set; }

        [JsonPropertyName("commonName")]
        public string? CommonName { get; set; }

        [JsonPropertyName("slug")]
        public string? Slug { get; set; }

        [JsonPropertyName("imageUrl")]
        public string? ImageUrl { get; set; }

        [JsonPropertyName("regions")]
        public string? Regions { get; set; }

        [JsonPropertyName("states")]
        public string? States { get; set; }

        [JsonPropertyName("seasons")]
        public string? Seasons { get; set; }

        [JsonPropertyName("author")]
        public string? Author { get; set; }

        [JsonPropertyName("authorUrl")]
        public string? AuthorUrl { get; set; }

        [JsonPropertyName("source")]
        public string? Source { get; set; }

        [JsonPropertyName("sourceUrl")]
        public string? SourceUrl { get; set; }

        [JsonPropertyName("license")]
        public string? License { get; set; }

        [JsonPropertyName("licenseUrl")]
        public string? LicenseUrl { get; set; }

        [JsonPropertyName("attributionText")]
        public string? AttributionText { get; set; }

        [JsonPropertyName("edibility")]
        public string? Edibility { get; set; }

        [JsonPropertyName("information")]
        public string? Information { get; set; }

        [JsonPropertyName("averageWidth")]
        public string? AverageWidth { get; set; }

        [JsonPropertyName("capShape")]
        public string? CapShape { get; set; }

        [JsonPropertyName("color")]
        public string? Color { get; set; }

        [JsonPropertyName("gillAttachment")]
        public string? GillAttachment { get; set; }

        [JsonPropertyName("averageHeight")]
        public string? AverageHeight { get; set; }

        [JsonPropertyName("stemRootType")]
        public string? StemRootType { get; set; }

        [JsonPropertyName("habitat")]
        public string? Habitat { get; set; }
    }
}