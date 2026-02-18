using System.Net;
using System.Net.Http.Json;
using AppServices;

namespace WebApiTests;

public class DemoIntegrationTests(WebApiTestFixture fixture) : IClassFixture<WebApiTestFixture>
{
    [Fact]
    public async Task GetArtists_ReturnsOk()
    {
        // Act
        var response = await fixture.HttpClient.GetAsync("/artists");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetStages_ReturnsOk()
    {
        // Act
        var response = await fixture.HttpClient.GetAsync("/stages");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetEvents_ReturnsOk()
    {
        // Act
        var response = await fixture.HttpClient.GetAsync("/events");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}