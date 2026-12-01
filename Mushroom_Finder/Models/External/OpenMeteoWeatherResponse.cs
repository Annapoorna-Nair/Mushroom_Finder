using System.Text.Json.Serialization;

namespace Mushroom_Finder.Models.External;

public sealed class OpenMeteoWeatherResponse
{
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }

    [JsonPropertyName("current_units")]
    public OpenMeteoCurrentUnits? CurrentUnits { get; set; }

    [JsonPropertyName("current")]
    public OpenMeteoCurrentWeather? Current { get; set; }
}

public sealed class OpenMeteoCurrentUnits
{
    [JsonPropertyName("time")]
    public string? Time { get; set; }

    [JsonPropertyName("temperature_2m")]
    public string? Temperature2m { get; set; }

    [JsonPropertyName("relative_humidity_2m")]
    public string? RelativeHumidity2m { get; set; }

    [JsonPropertyName("precipitation")]
    public string? Precipitation { get; set; }

    [JsonPropertyName("weather_code")]
    public string? WeatherCode { get; set; }
}

public sealed class OpenMeteoCurrentWeather
{
    [JsonPropertyName("time")]
    public string? Time { get; set; }

    [JsonPropertyName("temperature_2m")]
    public double? Temperature2m { get; set; }

    [JsonPropertyName("relative_humidity_2m")]
    public double? RelativeHumidity2m { get; set; }

    [JsonPropertyName("precipitation")]
    public double? Precipitation { get; set; }

    [JsonPropertyName("weather_code")]
    public int? WeatherCode { get; set; }
}