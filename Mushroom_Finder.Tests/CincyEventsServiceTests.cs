using System.Net;
using System.Text;
using System.Text.Json;
using Mushroom_Finder.Services;

namespace Mushroom_Finder.Tests;

public sealed class CincyEventsServiceTests
{
    [Fact]
    public async Task GetUpcomingEventsAsync_filters_past_events_and_groups_recurring_events()
    {
        var now = DateTimeOffset.UtcNow;
        var payload = new[]
        {
            new
            {
                externalId = "past-1",
                name = "Nature Walk: Birding!",
                description = "Past occurrence",
                startsAt = now.AddDays(-2).ToString("O"),
                endsAt = now.AddDays(-2).AddHours(2).ToString("O"),
                location = "Ault Park",
                address = "1 Test Ave",
                category = "festivals-community",
                price = (decimal?)null,
                maxPrice = (decimal?)null,
                imageUrl = "https://example.com/image1.jpg",
                eventUrl = "https://example.com/event-past",
                source = "Test Source"
            },
            new
            {
                externalId = "future-1",
                name = "Nature Walk: Birding!",
                description = "Future occurrence one",
                startsAt = now.AddDays(1).ToString("O"),
                endsAt = now.AddDays(1).AddHours(2).ToString("O"),
                location = "Ault Park",
                address = "1 Test Ave",
                category = "festivals-community",
                price = (decimal?)null,
                maxPrice = (decimal?)null,
                imageUrl = "https://example.com/image1.jpg",
                eventUrl = "https://example.com/event-1",
                source = "Test Source"
            },
            new
            {
                externalId = "future-2",
                name = "Nature Walk Birding",
                description = "Future occurrence two",
                startsAt = now.AddDays(3).ToString("O"),
                endsAt = now.AddDays(3).AddHours(2).ToString("O"),
                location = "ault park",
                address = "1 Test Ave",
                category = "festivals-community",
                price = (decimal?)null,
                maxPrice = (decimal?)null,
                imageUrl = "https://example.com/image1.jpg",
                eventUrl = "https://example.com/event-2",
                source = "Test Source"
            },
            new
            {
                externalId = "future-other",
                name = "Indoor Music Night",
                description = "Different event",
                startsAt = now.AddDays(2).ToString("O"),
                endsAt = now.AddDays(2).AddHours(2).ToString("O"),
                location = "Music Hall",
                address = "2 Test Ave",
                category = "music-concerts",
                price = (decimal?)15,
                maxPrice = (decimal?)35,
                imageUrl = "https://example.com/image2.jpg",
                eventUrl = "https://example.com/event-3",
                source = "Test Source"
            }
        };

        var service = CreateServiceWithJson(payload);

        var result = await service.GetUpcomingEventsAsync();

        Assert.True(result.Success);
        Assert.Null(result.ErrorMessage);
        Assert.Equal(2, result.Events.Count);

        var groupedNatureEvent = result.Events.Single(evt => evt.Name.Contains("Nature Walk", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(2, groupedNatureEvent.Occurrences.Count);
        Assert.All(groupedNatureEvent.Occurrences, occurrence => Assert.True(occurrence.StartsAt >= now));
    }

    [Fact]
    public async Task GetUpcomingEventsAsync_applies_six_card_limit_after_grouping()
    {
        var now = DateTimeOffset.UtcNow;
        var payload = Enumerable.Range(1, 8)
            .Select(index => new
            {
                externalId = $"event-{index}",
                name = $"Event {index}",
                description = "General community event",
                startsAt = now.AddDays(index).ToString("O"),
                endsAt = now.AddDays(index).AddHours(2).ToString("O"),
                location = $"Location {index}",
                address = "Test",
                category = "festivals-community",
                price = (decimal?)null,
                maxPrice = (decimal?)null,
                imageUrl = "https://example.com/image.jpg",
                eventUrl = $"https://example.com/event-{index}",
                source = "Test Source"
            })
            .Concat(new[]
            {
                new
                {
                    externalId = "event-1-repeat",
                    name = "Event 1",
                    description = "Recurring",
                    startsAt = now.AddDays(20).ToString("O"),
                    endsAt = now.AddDays(20).AddHours(2).ToString("O"),
                    location = "Location 1",
                    address = "Test",
                    category = "festivals-community",
                    price = (decimal?)null,
                    maxPrice = (decimal?)null,
                    imageUrl = "https://example.com/image.jpg",
                    eventUrl = "https://example.com/event-1-repeat",
                    source = "Test Source"
                }
            })
            .ToArray();

        var service = CreateServiceWithJson(payload);

        var result = await service.GetUpcomingEventsAsync();

        Assert.True(result.Success);
        Assert.Equal(6, result.Events.Count);
        Assert.Equal(2, result.Events.Single(evt => evt.Name == "Event 1").Occurrences.Count);
    }

    [Fact]
    public async Task GetUpcomingEventsAsync_returns_failure_when_http_request_fails()
    {
        var client = new HttpClient(new ThrowingHttpMessageHandler(new HttpRequestException("network error")))
        {
            BaseAddress = new Uri("https://example.test/")
        };

        var service = new CincyEventsService(client);

        var result = await service.GetUpcomingEventsAsync();

        Assert.False(result.Success);
        Assert.Equal("Community events are unavailable right now. Please try again later.", result.ErrorMessage);
        Assert.Empty(result.Events);
    }

    private static CincyEventsService CreateServiceWithJson<T>(T payload)
    {
        var json = JsonSerializer.Serialize(payload);
        var client = new HttpClient(new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        }))
        {
            BaseAddress = new Uri("https://example.test/")
        };

        return new CincyEventsService(client);
    }

    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handler)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(handler(request));
        }
    }

    private sealed class ThrowingHttpMessageHandler(Exception exception)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            throw exception;
        }
    }
}
