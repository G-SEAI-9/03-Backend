using MyApp;

public class MathUtilsTests
{
    [Fact]
    public void Average_Throws_OnNullOrEmpty()
    {
        Assert.Throws<ArgumentNullException>(() => MathUtils.Average(null!));
        Assert.Throws<ArgumentException>(() => MathUtils.Average([]));
    }

    [Fact]
    public void Average_ReturnsExpected()
    {
        var result = MathUtils.Average([2, 4, 6]);
        Assert.Equal(4.0, result, precision: 5); // floating-point assertion with tolerance
    }
}
