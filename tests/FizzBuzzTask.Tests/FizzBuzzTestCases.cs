namespace FizzBuzzTask.Tests;

public class FizzBuzzTestCases
{
    private readonly FizzBuzzDetector _detector = new();
    private const string Input = """
            Mary had a little lamb
            Little lamb, little lamb
            Mary had a little lamb
            It's fleece was white as snow
            """;

    [Fact]
    public void GetOverlappings_AkvelonExample_ReturnsExpectedResult()
    {
        // Act
        FizzBuzzResult result = _detector.GetOverLappings(Input);

        // Assert
        string expectedOutput = """
                Mary had Fizz little Buzz
                Fizz lamb, little Fizz
                Buzz had Fizz little lamb
                FizzBuzz fleece was Fizz as Buzz
                """;

        Assert.Equal(expectedOutput, result.Output);
    }

    [Fact]
    public void GetOverlappings_AkvelonExample_ReturnsCorrectFizzCount()
    {
        // Act
        FizzBuzzResult result = _detector.GetOverLappings(Input);

        // Assert
        Assert.Equal(5, result.FizzCount);
    }
    [Fact]
    public void GetOverlappings_AkvelonExample_ReturnsCorrectBuzzCount()
    {
        // Act
        FizzBuzzResult result = _detector.GetOverLappings(Input);

        // Assert
        Assert.Equal(3, result.BuzzCount);
    }
    [Fact]
    public void GetOverlappings_AkvelonExample_ReturnsCorrectFizzBuzzCount()
    {
        // Act
        FizzBuzzResult result = _detector.GetOverLappings(Input);

        // Assert
        Assert.Equal(1, result.FizzBuzzCount);
    }

    
    [Fact]
    public void GetOverlappings_AkvelonExample_ReturnsCorrectTotalCount()
    {
        // Act
        FizzBuzzResult result = _detector.GetOverLappings(Input);

        // Assert
        Assert.Equal(9, result.Count);
    }
    [Fact]
    public void GetOverlappings_NullInput_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => _detector.GetOverLappings(null!));
    }
    [Theory]
    [InlineData("Hello")]
    [InlineData("A")]
    public void GetOverlappings_InputShorterThanMinimum_ThrowsArgumentException(
            string input)
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _detector.GetOverLappings(input));
    }
}
