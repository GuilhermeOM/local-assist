using System.Net;
using FluentAssertions;
using Moq;
using Moq.Protected;

namespace Local.Assist.UnitTest.HttpClients;

public sealed class HttpClientTests
{
    [Fact]
    public async Task GetGeoInfoAsync_WhenResponseIsValid_ParsesCoordinatesAndEscapesQuery()
    {
        // Arrange
        var handler = new Mock<HttpMessageHandler>();
        Uri? requestUri = null;

        handler.Protected().Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((request, _) => requestUri = request.RequestUri)
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("[{\"lat\":\"-23.5\",\"lon\":\"-46.6\",\"display_name\":\"São Paulo\"}]") });

        using var http = new HttpClient(handler.Object) { BaseAddress = new Uri("https://example.test") };

        var client = new NominatimHttpClient(http);

        // Act
        var result = await client.GetGeoInfoAsync("São Paulo", "SP");

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().ContainSingle().Which.Lat.Should().Be(-23.5);
        requestUri!.Query.Should().Contain("city=S%C3%A3o%20Paulo").And.Contain("state=SP");
    }

    [Fact]
    public async Task GetGeoInfoAsync_WhenServerReturnsError_ReturnsFailure()
    {
        // Arrange
        var handler = new Mock<HttpMessageHandler>();

        handler.Protected().Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));

        using var http = new HttpClient(handler.Object) { BaseAddress = new Uri("https://example.test") };

        // Act
        var result = await new NominatimHttpClient(http).GetGeoInfoAsync("City", "State");

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.GetStatusCode().Should().Be(HttpStatusCode.ServiceUnavailable);
    }

    [Fact]
    public async Task GetWeatherForecastAsync_WhenServerReturnsError_ReturnsFailure()
    {
        // Arrange
        var handler = new Mock<HttpMessageHandler>();

        handler.Protected().Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.BadRequest));

        using var http = new HttpClient(handler.Object) { BaseAddress = new Uri("https://example.test") };

        // Act
        var result = await new OpenMeteoHttpClient(http).GetWeatherForecastAsync(1, 2, new DateOnly(2026, 12, 21));

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.GetStatusCode().Should().Be(HttpStatusCode.BadRequest);
    }
}
