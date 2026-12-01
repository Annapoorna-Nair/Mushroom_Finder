using System.Net.Http.Json;
using Mushroom_Finder.Models.External;

namespace Mushroom_Finder.Services;

public sealed class OpenMeteoService
{
    private const int DefaultLocationCount = 6;

    private readonly HttpClient _httpClient;

    public OpenMeteoService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<OpenMeteoLocationSearchResult> SearchLocationsAsync(string cityQuery, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(cityQuery))
        {
            return new OpenMeteoLocationSearchResult(true, null, []);
        }

        var encoded = Uri.EscapeDataString(cityQuery.Trim());
        var requestUri = $"https://geocoding-api.open-meteo.com/v1/search?name={encoded}&count={DefaultLocationCount}&language=en&format=json";

        try
        {
            var response = await _httpClient.GetFromJsonAsync<OpenMeteoGeocodingResponse>(requestUri, cancellationToken);
            var locations = (response?.Results ?? [])
                .Select(location => new OpenMeteoLocationDto(
                    location.Name,
                    location.Admin1,
                    location.Country,
                    location.Latitude,
                    location.Longitude))
                .ToList();

            return new OpenMeteoLocationSearchResult(true, null, locations);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new OpenMeteoLocationSearchResult(false, "Open-Meteo location lookup timed out. Please try again.", []);
        }
        catch (HttpRequestException)
        {
            return new OpenMeteoLocationSearchResult(false, "Open-Meteo location service is currently unavailable.", []);
        }
        catch (NotSupportedException)
        {
            return new OpenMeteoLocationSearchResult(false, "Open-Meteo location service returned an unexpected response.", []);
        }
        catch (System.Text.Json.JsonException)
        {
            return new OpenMeteoLocationSearchResult(false, "Open-Meteo location service returned an unexpected response.", []);
        }
    }

    public async Task<OpenMeteoWeatherResult> GetCurrentWeatherAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        var requestUri = $"https://api.open-meteo.com/v1/forecast?latitude={latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}&longitude={longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}&current=temperature_2m,relative_humidity_2m,precipitation,weather_code";

        try
        {
            var response = await _httpClient.GetFromJsonAsync<OpenMeteoWeatherResponse>(requestUri, cancellationToken);
            if (response?.Current is null || response.CurrentUnits is null)
            {
                return new OpenMeteoWeatherResult(false, "Weather observations are unavailable right now.", null);
            }

            var observation = new OpenMeteoWeatherDto(
                response.Current.Time,
                response.Timezone,
                response.Current.Temperature2m,
                response.CurrentUnits.Temperature2m,
                response.Current.RelativeHumidity2m,
                response.CurrentUnits.RelativeHumidity2m,
                response.Current.Precipitation,
                response.CurrentUnits.Precipitation,
                GetWeatherConditionLabel(response.Current.WeatherCode));

            return new OpenMeteoWeatherResult(true, null, observation);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new OpenMeteoWeatherResult(false, "Open-Meteo weather service timed out. Please try again.", null);
        }
        catch (HttpRequestException)
        {
            return new OpenMeteoWeatherResult(false, "Open-Meteo weather service is currently unavailable.", null);
        }
        catch (NotSupportedException)
        {
            return new OpenMeteoWeatherResult(false, "Open-Meteo weather service returned an unexpected response.", null);
        }
        catch (System.Text.Json.JsonException)
        {
            return new OpenMeteoWeatherResult(false, "Open-Meteo weather service returned an unexpected response.", null);
        }
    }

    private static string GetWeatherConditionLabel(int? weatherCode)
    {
        return weatherCode switch
        {
            0 => "Clear sky",
            1 => "Mainly clear",
            2 => "Partly cloudy",
            3 => "Overcast",
            45 or 48 => "Fog",
            51 or 53 or 55 => "Drizzle",
            56 or 57 => "Freezing drizzle",
            61 or 63 or 65 => "Rain",
            66 or 67 => "Freezing rain",
            71 or 73 or 75 => "Snow fall",
            77 => "Snow grains",
            80 or 81 or 82 => "Rain showers",
            85 or 86 => "Snow showers",
            95 => "Thunderstorm",
            96 or 99 => "Thunderstorm with hail",
            _ => "Unknown"
        };
    }
}

public sealed record OpenMeteoLocationDto(
    string Name,
    string? Region,
    string? Country,
    double Latitude,
    double Longitude)
{
    public string DisplayName => string.IsNullOrWhiteSpace(Region)
        ? $"{Name}, {Country}".Trim().Trim(',')
        : $"{Name}, {Region}, {Country}".Trim().Trim(',');
}

public sealed record OpenMeteoLocationSearchResult(
    bool Success,
    string? ErrorMessage,
    IReadOnlyList<OpenMeteoLocationDto> Locations);

public sealed record OpenMeteoWeatherDto(
    string? ObservationTime,
    string? Timezone,
    double? Temperature,
    string? TemperatureUnit,
    double? RelativeHumidity,
    string? RelativeHumidityUnit,
    double? Precipitation,
    string? PrecipitationUnit,
    string WeatherCondition);

public sealed record OpenMeteoWeatherResult(
    bool Success,
    string? ErrorMessage,
    OpenMeteoWeatherDto? Observation);