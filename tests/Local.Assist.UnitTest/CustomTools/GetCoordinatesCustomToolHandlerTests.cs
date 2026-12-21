using FluentAssertions;
using Local.Assist.Application.CustomTools.Location.GetCoordinates;
using Local.Assist.Domain.HttpClients.Nominatim;
using Local.Assist.Domain.HttpClients.Nominatim.Responses;
using Local.Assist.Domain.Shared;
using Moq;

namespace Local.Assist.UnitTest.CustomTools;

public sealed class GetCoordinatesCustomToolHandlerTests
{
    private readonly Mock<INominatimHttpClient> _nominatimHttpClientMock;

    public GetCoordinatesCustomToolHandlerTests()
    {
        _nominatimHttpClientMock = new Mock<INominatimHttpClient>();
    }

    [Fact]
    public async Task HandleAsync_WhenClientSucceeds_ReturnsCoordinates()
    {
        // Arrange
        var coordinates = new GetGeoInfoResponse(-23.5, -46.6, "São Paulo");

        using var cancellation = new CancellationTokenSource();

        _nominatimHttpClientMock.Setup(x => x.GetGeoInfoAsync("São Paulo", "SP", cancellation.Token))
            .ReturnsAsync(Result.Success(new[] { coordinates }));

        var handler = new GetCoordinatesCustomToolHandler(_nominatimHttpClientMock.Object);

        // Act
        var result = await handler.HandleAsync(new("São Paulo", "SP"), cancellation.Token);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Contain("-23.5").And.Contain("-46.6");
        _nominatimHttpClientMock.Verify(x => x.GetGeoInfoAsync("São Paulo", "SP", cancellation.Token), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenClientFails_ReturnsFailureDescription()
    {
        // Arrange
        _nominatimHttpClientMock.Setup(x => x.GetGeoInfoAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<GetGeoInfoResponse[]>(new Error("unavailable", "Service unavailable")));

        var handler = new GetCoordinatesCustomToolHandler(_nominatimHttpClientMock.Object);

        // Act
        var result = await handler.HandleAsync(new("City", "State"));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Service unavailable");
    }
}
