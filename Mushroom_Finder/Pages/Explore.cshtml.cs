using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Mushroom_Finder.Services;

namespace Mushroom_Finder.Pages;

public class ExploreModel : PageModel
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly TimeZoneInfo CincinnatiTimeZone = ResolveCincinnatiTimeZone();

    private readonly GbifService _gbifService;
    private readonly OpenMeteoService _openMeteoService;
    private readonly CincyEventsService _cincyEventsService;

    public ExploreModel(GbifService gbifService, OpenMeteoService openMeteoService, CincyEventsService cincyEventsService)
    {
        _gbifService = gbifService;
        _openMeteoService = openMeteoService;
        _cincyEventsService = cincyEventsService;
    }

    [BindProperty]
    [Display(Name = "Species name")]
    public string SpeciesQuery { get; set; } = string.Empty;

    [BindProperty]
    [Display(Name = "City or town")]
    public string WeatherCityQuery { get; set; } = string.Empty;

    [BindProperty]
    public int? SelectedLocationIndex { get; set; }

    [BindProperty]
    public string WeatherCandidatesJson { get; set; } = string.Empty;

    public IReadOnlyList<SpeciesResultViewModel> SpeciesResults { get; private set; } = [];

    public IReadOnlyList<LocationOptionViewModel> WeatherLocationOptions { get; private set; } = [];

    public WeatherObservationViewModel? WeatherObservation { get; private set; }

    public string? SelectedLocationDisplayName { get; private set; }

    public string? SpeciesErrorMessage { get; private set; }

    public string? WeatherErrorMessage { get; private set; }

    public string? CommunityEventsErrorMessage { get; private set; }

    public IReadOnlyList<CommunityEventViewModel> CommunityEvents { get; private set; } = [];

    public bool SpeciesSearched { get; private set; }

    public bool WeatherSearched { get; private set; }

    public bool WeatherSelectionRequired => WeatherLocationOptions.Count > 1 && WeatherObservation is null && string.IsNullOrWhiteSpace(WeatherErrorMessage);

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        await LoadCommunityEventsAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostSearchSpeciesAsync(CancellationToken cancellationToken)
    {
        SpeciesSearched = true;
        SpeciesQuery = (SpeciesQuery ?? string.Empty).Trim();
        await LoadCommunityEventsAsync(cancellationToken);

        if (SpeciesQuery.Length == 0)
        {
            SpeciesErrorMessage = "Enter a mushroom species or taxonomy keyword to search GBIF.";
            return Page();
        }

        var result = await _gbifService.SearchSpeciesAsync(SpeciesQuery, cancellationToken);
        if (!result.Success)
        {
            SpeciesErrorMessage = result.ErrorMessage;
            return Page();
        }

        SpeciesResults = result.Species
            .Select(item => new SpeciesResultViewModel(
                item.ScientificName,
                item.CommonName,
                item.Family,
                item.Genus,
                item.Kingdom))
            .ToList();

        return Page();
    }

    public async Task<IActionResult> OnPostSearchWeatherAsync(CancellationToken cancellationToken)
    {
        WeatherSearched = true;
        WeatherCityQuery = (WeatherCityQuery ?? string.Empty).Trim();
        await LoadCommunityEventsAsync(cancellationToken);

        if (WeatherCityQuery.Length == 0)
        {
            WeatherErrorMessage = "Enter a city or town to look up outdoor conditions.";
            return Page();
        }

        var locationResult = await _openMeteoService.SearchLocationsAsync(WeatherCityQuery, cancellationToken);
        if (!locationResult.Success)
        {
            WeatherErrorMessage = locationResult.ErrorMessage;
            return Page();
        }

        if (locationResult.Locations.Count == 0)
        {
            WeatherLocationOptions = [];
            WeatherCandidatesJson = string.Empty;
            return Page();
        }

        WeatherLocationOptions = locationResult.Locations
            .Select((location, index) => new LocationOptionViewModel(index, location.DisplayName))
            .ToList();

        WeatherCandidatesJson = JsonSerializer.Serialize(locationResult.Locations, JsonOptions);

        if (locationResult.Locations.Count == 1)
        {
            await LoadWeatherForLocationAsync(locationResult.Locations[0], cancellationToken);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostSelectWeatherLocationAsync(CancellationToken cancellationToken)
    {
        WeatherSearched = true;
        WeatherCityQuery = (WeatherCityQuery ?? string.Empty).Trim();
        await LoadCommunityEventsAsync(cancellationToken);

        if (!TryReadCandidateLocations(out var candidateLocations) || candidateLocations.Count == 0)
        {
            WeatherErrorMessage = "Location options expired. Search for a city again.";
            return Page();
        }

        WeatherLocationOptions = candidateLocations
            .Select((location, index) => new LocationOptionViewModel(index, location.DisplayName))
            .ToList();

        WeatherCandidatesJson = JsonSerializer.Serialize(candidateLocations, JsonOptions);

        if (!SelectedLocationIndex.HasValue || SelectedLocationIndex.Value < 0 || SelectedLocationIndex.Value >= candidateLocations.Count)
        {
            WeatherErrorMessage = "Select a location before requesting weather conditions.";
            return Page();
        }

        await LoadWeatherForLocationAsync(candidateLocations[SelectedLocationIndex.Value], cancellationToken);
        return Page();
    }

    private bool TryReadCandidateLocations(out List<OpenMeteoLocationDto> locations)
    {
        locations = [];

        if (string.IsNullOrWhiteSpace(WeatherCandidatesJson))
        {
            return false;
        }

        try
        {
            locations = JsonSerializer.Deserialize<List<OpenMeteoLocationDto>>(WeatherCandidatesJson, JsonOptions) ?? [];
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private async Task LoadWeatherForLocationAsync(OpenMeteoLocationDto location, CancellationToken cancellationToken)
    {
        SelectedLocationDisplayName = location.DisplayName;

        var weatherResult = await _openMeteoService.GetCurrentWeatherAsync(location.Latitude, location.Longitude, cancellationToken);
        if (!weatherResult.Success || weatherResult.Observation is null)
        {
            WeatherErrorMessage = weatherResult.ErrorMessage ?? "Weather observations are unavailable right now.";
            WeatherObservation = null;
            return;
        }

        WeatherObservation = new WeatherObservationViewModel(
            FormatObservationTime(weatherResult.Observation.ObservationTime),
            weatherResult.Observation.Timezone ?? "Unknown timezone",
            weatherResult.Observation.Temperature,
            weatherResult.Observation.TemperatureUnit ?? "",
            weatherResult.Observation.RelativeHumidity,
            weatherResult.Observation.RelativeHumidityUnit ?? "",
            weatherResult.Observation.Precipitation,
            weatherResult.Observation.PrecipitationUnit ?? "",
            weatherResult.Observation.WeatherCondition);
    }

    private static string FormatObservationTime(string? observationTime)
    {
        if (string.IsNullOrWhiteSpace(observationTime))
        {
            return "Unknown";
        }

        if (DateTimeOffset.TryParse(observationTime, out var parsed))
        {
            return parsed.ToLocalTime().ToString("MMM d, yyyy h:mm tt");
        }

        return observationTime;
    }

    private async Task LoadCommunityEventsAsync(CancellationToken cancellationToken)
    {
        var result = await _cincyEventsService.GetUpcomingEventsAsync(cancellationToken);
        if (!result.Success)
        {
            CommunityEventsErrorMessage = result.ErrorMessage ?? "Community events are unavailable right now.";
            CommunityEvents = [];
            return;
        }

        CommunityEventsErrorMessage = null;
        CommunityEvents = result.Events
            .Select(evt => new CommunityEventViewModel(
                evt.Name,
                string.IsNullOrWhiteSpace(evt.Location) ? "Location unavailable" : evt.Location.Trim(),
                FormatCategory(evt.Category),
                BuildShortDescription(evt.Description),
                TryGetHttpUrl(evt.ImageUrl),
                evt.Occurrences
                    .Select(occurrence => new CommunityEventOccurrenceViewModel(
                        FormatEventDateTime(occurrence.StartsAt),
                        TryGetHttpUrl(occurrence.EventUrl)))
                    .ToList(),
                string.IsNullOrWhiteSpace(evt.Source) ? "Cincy Events API" : evt.Source.Trim()))
            .ToList();
    }

    private static string FormatEventDateTime(DateTimeOffset start)
    {
        var easternTime = TimeZoneInfo.ConvertTime(start, CincinnatiTimeZone);
        return easternTime.ToString("MMM d, yyyy h:mm tt 'ET'");
    }

    private static string BuildShortDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return "No description is available for this event.";
        }

        var normalized = string.Join(' ', description
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0));

        if (normalized.Length <= 220)
        {
            return normalized;
        }

        return normalized[..217] + "...";
    }

    private static string FormatCategory(string? category)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            return "Uncategorized";
        }

        var formatted = string.Join(' ', category
            .Split(['-', '_'], StringSplitOptions.RemoveEmptyEntries)
            .Select(token => token.Length == 0
                ? token
                : char.ToUpperInvariant(token[0]) + token[1..].ToLowerInvariant()));

        return string.Equals(formatted, "Festivals Community", StringComparison.Ordinal)
            ? "Festivals & Community"
            : formatted;
    }

    private static Uri? TryGetHttpUrl(string? value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
        {
            return null;
        }

        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
        {
            return null;
        }

        return uri;
    }

    private static TimeZoneInfo ResolveCincinnatiTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        }
        catch (InvalidTimeZoneException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        }
    }

    public sealed record SpeciesResultViewModel(
        string ScientificName,
        string? CommonName,
        string Family,
        string Genus,
        string Kingdom);

    public sealed record LocationOptionViewModel(int Index, string DisplayName);

    public sealed record WeatherObservationViewModel(
        string ObservationTime,
        string Timezone,
        double? Temperature,
        string TemperatureUnit,
        double? RelativeHumidity,
        string RelativeHumidityUnit,
        double? Precipitation,
        string PrecipitationUnit,
        string WeatherCondition);

    public sealed record CommunityEventViewModel(
        string Name,
        string Location,
        string Category,
        string Description,
        Uri? ImageUrl,
        IReadOnlyList<CommunityEventOccurrenceViewModel> Occurrences,
        string Source);

    public sealed record CommunityEventOccurrenceViewModel(
        string DateTimeDisplay,
        Uri? EventUrl);
}
