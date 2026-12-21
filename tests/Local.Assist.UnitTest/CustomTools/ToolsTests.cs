using FluentAssertions;
using Local.Assist.Application.CustomTools;

namespace Local.Assist.UnitTest.CustomTools;

public sealed class ToolsTests
{
    [Fact]
    public void GetWeather_WhenDateIsValid_ParsesDate()
    {
        // Arrange
        // No setup is required.

        // Act
        var tool = Tools.GetWeather(-23.5, -46.6, "2026-12-21");

        // Assert
        tool.Date.Should().Be(new DateOnly(2026, 12, 21));
        tool.Latitude.Should().Be(-23.5);
        tool.Longitude.Should().Be(-46.6);
    }

    [Fact]
    public void GetWeather_WhenDateIsInvalid_ThrowsArgumentException()
    {
        // Arrange
        // No setup is required.

        // Act
        var act = () => Tools.GetWeather(1, 2, "invalid");

        // Assert
        act.Should().Throw<ArgumentException>().WithParameterName("date");
    }
}
