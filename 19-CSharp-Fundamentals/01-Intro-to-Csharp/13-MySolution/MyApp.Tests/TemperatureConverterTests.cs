using MyApp;

public class TemperatureConverterTests
{
    [Theory]
    [InlineData(0, 32)]
    [InlineData(100, 212)]
    public void CelsiusToFahrenheit_KnownPoints(double c, double f) =>
        Assert.Equal(f, TemperatureConverter.CelsiusToFahrenheit(c), 5);

    [Fact]
    public void CelsiusToFahrenheit_InRange()
    {
        var f = TemperatureConverter.CelsiusToFahrenheit(20);
        Assert.InRange(f, 67.9, 68.1);
    }
}
