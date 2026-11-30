using System.Net.Http.Json;
using Mushroom_Finder.Models.External;

namespace Mushroom_Finder.Services;

public sealed class GbifService
{
    private const int FungiKingdomKey = 5;
    private const int DefaultLimit = 8;

    private readonly HttpClient _httpClient;

    public GbifService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<GbifSpeciesSearchResult> SearchSpeciesAsync(string query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return new GbifSpeciesSearchResult(true, null, []);
        }

        var encodedQuery = Uri.EscapeDataString(query.Trim());
        var requestUri = $"https://api.gbif.org/v1/species/search?q={encodedQuery}&kingdomKey={FungiKingdomKey}&rank=SPECIES&limit={DefaultLimit}";

        try
        {
            var response = await _httpClient.GetFromJsonAsync<GbifSpeciesResponse>(requestUri, cancellationToken);
            var species = (response?.Results ?? [])
                .Where(item => string.Equals(item.Kingdom, "Fungi", StringComparison.OrdinalIgnoreCase))
                .Select(item => new GbifSpeciesDto(
                    item.ScientificName?.Trim() ?? "Unknown species",
                    string.IsNullOrWhiteSpace(item.VernacularName) ? null : item.VernacularName.Trim(),
                    string.IsNullOrWhiteSpace(item.Family) ? "Unknown" : item.Family.Trim(),
                    string.IsNullOrWhiteSpace(item.Genus) ? "Unknown" : item.Genus.Trim(),
                    string.IsNullOrWhiteSpace(item.Kingdom) ? "Unknown" : item.Kingdom.Trim()))
                .Distinct()
                .Take(DefaultLimit)
                .ToList();

            return new GbifSpeciesSearchResult(true, null, species);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new GbifSpeciesSearchResult(false, "GBIF is taking too long to respond. Please try again.", []);
        }
        catch (HttpRequestException)
        {
            return new GbifSpeciesSearchResult(false, "GBIF is currently unavailable. Please try again later.", []);
        }
        catch (NotSupportedException)
        {
            return new GbifSpeciesSearchResult(false, "GBIF returned data in an unexpected format.", []);
        }
        catch (System.Text.Json.JsonException)
        {
            return new GbifSpeciesSearchResult(false, "GBIF returned data in an unexpected format.", []);
        }
    }
}

public sealed record GbifSpeciesDto(
    string ScientificName,
    string? CommonName,
    string Family,
    string Genus,
    string Kingdom);

public sealed record GbifSpeciesSearchResult(
    bool Success,
    string? ErrorMessage,
    IReadOnlyList<GbifSpeciesDto> Species);