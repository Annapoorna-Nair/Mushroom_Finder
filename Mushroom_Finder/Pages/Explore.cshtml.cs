using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Mushroom_Finder.Services;

namespace Mushroom_Finder.Pages;

public class ExploreModel : PageModel
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly GbifService _gbifService;
    private readonly OpenMeteoService _openMeteoService;

    public ExploreModel(GbifService gbifService, OpenMeteoService openMeteoService)
    {
        _gbifService = gbifService;
        _openMeteoService = openMeteoService;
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

    public bool SpeciesSearched { get; private set; }

    public bool WeatherSearched { get; private set; }

    public bool WeatherSelectionRequired => WeatherLocationOptions.Count > 1 && WeatherObservation is null && string.IsNullOrWhiteSpace(WeatherErrorMessage);

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostSearchSpeciesAsync(CancellationToken cancellationToken)
    {
        SpeciesSearched = true;
        SpeciesQuery = (SpeciesQuery ?? string.Empty).Trim();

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
}
