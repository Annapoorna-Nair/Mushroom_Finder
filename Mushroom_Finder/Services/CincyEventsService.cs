using System.Globalization;
using System.Net.Http.Json;
using Mushroom_Finder.Models.External;

namespace Mushroom_Finder.Services;

public sealed class CincyEventsService
{
    private const int DefaultLimit = 6;

    private static readonly string[] NatureOutdoorKeywords =
    [
        "outdoor",
        "nature",
        "wildlife",
        "hiking",
        "hike",
        "gardening",
        "garden",
        "park",
        "trail",
        "foraging",
        "mushroom"
    ];

    private static readonly string[] CommunityEntertainmentKeywords =
    [
        "community",
        "festival",
        "music",
        "concert",
        "arts",
        "culture",
        "show",
        "entertainment",
        "bingo"
    ];

    private readonly HttpClient _httpClient;

    public CincyEventsService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CincyEventsQueryResult> GetUpcomingEventsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<CincyEventResponse>>("api/events", cancellationToken);
            var now = DateTimeOffset.UtcNow;

            var groupedEvents = (response ?? [])
                .Select(MapToDto)
                .Where(evt => evt is not null)
                .Select(evt => evt!)
                .Where(evt => evt.StartsAt >= now)
                .GroupBy(evt => $"{NormalizeKeyPart(evt.Name)}|{NormalizeKeyPart(evt.Location)}")
                .Select(MapGroupToDto)
                .OrderBy(evt => GetPriorityBucket(evt))
                .ThenBy(evt => evt.StartsAt)
                .Take(DefaultLimit)
                .ToList();

            return new CincyEventsQueryResult(true, null, groupedEvents);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new CincyEventsQueryResult(false, "Community events are taking too long to load. Please try again.", []);
        }
        catch (HttpRequestException)
        {
            return new CincyEventsQueryResult(false, "Community events are unavailable right now. Please try again later.", []);
        }
        catch (NotSupportedException)
        {
            return new CincyEventsQueryResult(false, "Community events returned an unexpected response.", []);
        }
        catch (System.Text.Json.JsonException)
        {
            return new CincyEventsQueryResult(false, "Community events returned an unexpected response.", []);
        }
    }

    private static CincyEventDto? MapToDto(CincyEventResponse source)
    {
        if (string.IsNullOrWhiteSpace(source.StartsAt) || !DateTimeOffset.TryParse(source.StartsAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var startsAt))
        {
            return null;
        }

        return new CincyEventDto(
            source.ExternalId,
            string.IsNullOrWhiteSpace(source.Name) ? "Unnamed event" : source.Name.Trim(),
            source.Description,
            startsAt,
            source.Location,
            source.Category,
            source.ImageUrl,
            source.Source,
            [new CincyEventOccurrenceDto(startsAt, source.EventUrl)]);
    }

    private static CincyEventDto MapGroupToDto(IGrouping<string, CincyEventDto> group)
    {
        var ordered = group
            .OrderBy(item => item.StartsAt)
            .ToList();

        var primary = ordered[0];
        var description = ordered
            .Select(item => item.Description)
            .FirstOrDefault(text => !string.IsNullOrWhiteSpace(text));
        var category = ordered
            .Select(item => item.Category)
            .FirstOrDefault(text => !string.IsNullOrWhiteSpace(text));
        var imageUrl = ordered
            .Select(item => item.ImageUrl)
            .FirstOrDefault(text => !string.IsNullOrWhiteSpace(text));
        var source = ordered
            .Select(item => item.Source)
            .FirstOrDefault(text => !string.IsNullOrWhiteSpace(text));

        var occurrences = ordered
            .SelectMany(item => item.Occurrences)
            .OrderBy(item => item.StartsAt)
            .ToList();

        return new CincyEventDto(
            primary.ExternalId,
            primary.Name,
            description,
            primary.StartsAt,
            primary.Location,
            category,
            imageUrl,
            source,
            occurrences);
    }

    private static string NormalizeKeyPart(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var lowered = value.Trim().ToLowerInvariant();
        var normalizedChars = lowered
            .Select(ch => char.IsLetterOrDigit(ch) ? ch : ' ')
            .ToArray();

        return string.Join(' ', new string(normalizedChars)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    private static int GetPriorityBucket(CincyEventDto evt)
    {
        var searchable = BuildSearchText(evt);

        if (ContainsAny(searchable, NatureOutdoorKeywords))
        {
            return 0;
        }

        if (ContainsAny(searchable, CommunityEntertainmentKeywords))
        {
            return 1;
        }

        return 2;
    }

    private static string BuildSearchText(CincyEventDto evt)
    {
        var searchable = string.Join(' ', evt.Name, evt.Description ?? string.Empty, evt.Category ?? string.Empty, evt.Location ?? string.Empty)
            .ToLowerInvariant();

        return searchable;
    }

    private static bool ContainsAny(string searchable, IReadOnlyList<string> keywords)
    {
        foreach (var keyword in keywords)
        {
            if (searchable.Contains(keyword, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}

public sealed record CincyEventDto(
    string? ExternalId,
    string Name,
    string? Description,
    DateTimeOffset StartsAt,
    string? Location,
    string? Category,
    string? ImageUrl,
    string? Source,
    IReadOnlyList<CincyEventOccurrenceDto> Occurrences);

public sealed record CincyEventOccurrenceDto(
    DateTimeOffset StartsAt,
    string? EventUrl);

public sealed record CincyEventsQueryResult(
    bool Success,
    string? ErrorMessage,
    IReadOnlyList<CincyEventDto> Events);
