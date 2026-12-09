namespace FizzBuzzTask.Tests;

public class FizzBuzzTestCases
{
    private readonly FizzBuzzDetector _detector = new();
    private const string Input =
    "Mary had a little lamb Little lamb, little lamb Mary had a little lamb It's fleece was white as snow";

    [Fact]
    public void GetOverLappings_NullInput_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => _detector.GetOverLappings(null!)
        );

        Assert.Equal("input", exception.ParamName);
        Assert.StartsWith("Input cannot be null.", exception.Message);
    }
    [Fact]
    public void GetOverLappings_EmptyInput_ThrowsArgumentOutOfRangeException()
    {
        var detector = new FizzBuzzDetector();
        var input = "";

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => detector.GetOverLappings(input)
        );

        Assert.Equal("input", exception.ParamName);
        Assert.StartsWith(
            "Input length must be between 7 and 100 characters.",
            exception.Message
        );
    }
    [Fact]
    public void GetOverLappings_InputTooShort_ThrowsArgumentOutOfRangeException()
    {
        var detector = new FizzBuzzDetector();
        var input = "Hello";

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => detector.GetOverLappings(input)
        );

        Assert.Equal("input", exception.ParamName);
        Assert.StartsWith(
            "Input length must be between 7 and 100 characters.",
            exception.Message
        );
    }
    [Fact]
    public void GetOverLappings_InputTooLong_ThrowsArgumentOutOfRangeException()
    {
        var detector = new FizzBuzzDetector();
        var input = new string('a', 101);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => detector.GetOverLappings(input)
        );

        Assert.Equal("input", exception.ParamName);
        Assert.StartsWith(
            "Input length must be between 7 and 100 characters.",
            exception.Message
        );
    }
    
    [Fact]
    public void GetOverLappings_LessThanThreeWords_ReturnsOriginalInput()
    {
        var detector = new FizzBuzzDetector();
        var input = "Hello World";

        var result = detector.GetOverLappings(input);

        Assert.Equal(input, result.Output);
        Assert.Equal(0, result.Count);
    }

    [Fact]
    public void GetOverLappings_ThirdWord_ReplacesWithFizz()
    {
        var detector = new FizzBuzzDetector();
        var input = "One Two Three";

        var result = detector.GetOverLappings(input);

        Assert.Equal("One Two Fizz", result.Output);
        Assert.Equal(1, result.Count);
    }
    
    [Fact]
    public void GetOverLappings_FifthWord_ReplacesWithBuzz()
    {
        var detector = new FizzBuzzDetector();
        var input = "One Two Three Four Five";

        var result = detector.GetOverLappings(input);

        Assert.Equal("One Two Fizz Four Buzz", result.Output);
        Assert.Equal(2, result.Count);
    }
    [Fact]
    public void GetOverLappings_FifteenthWord_ReplacesWithFizzBuzz()
    {
        var detector = new FizzBuzzDetector();

        var input = "One Two Three Four Five Six Seven Eight Nine Ten " +
                    "Eleven Twelve Thirteen Fourteen Fifteen";

        var result = detector.GetOverLappings(input);

        Assert.Equal(
            "One Two Fizz Four Buzz Fizz Seven Eight Fizz Buzz " +
            "Eleven Fizz Thirteen Fourteen FizzBuzz",
            result.Output
        );

        Assert.Equal(7, result.Count);
    }
    
    [Fact]
    public void GetOverLappings_WordWithApostrophe_CountsAsOneWord()
    {
        var detector = new FizzBuzzDetector();
        var input = "One Two John's Four Five";

        var result = detector.GetOverLappings(input);

        Assert.Equal("One Two Fizz Four Buzz", result.Output);
        Assert.Equal(2, result.Count);
    }
    
    [Fact]
    public void GetOverLappings_PunctuationAndSpaces_PreservesSeparators()
    {
        var detector = new FizzBuzzDetector();
        var input = "One, Two! Three?";

        var result = detector.GetOverLappings(input);

        Assert.Equal("One, Two! Fizz?", result.Output);
        Assert.Equal(1, result.Count);
    }
    
    [Fact]
    public void GetOverLappings_MinimumLengthInput_IsAccepted()
    {
        var detector = new FizzBuzzDetector();
        var input = "1234567";

        var result = detector.GetOverLappings(input);

        Assert.Equal(input, result.Output);
        Assert.Equal(0, result.Count);
    }

    [Fact]
    public void GetOverLappings_MaximumLengthInput_IsAccepted()
    {
        var detector = new FizzBuzzDetector();
        var input = new string('a', 100);

        var result = detector.GetOverLappings(input);

        Assert.Equal(input, result.Output);
        Assert.Equal(0, result.Count);
    }
    
    [Fact]
    public void GetOverLappings_ConsecutivePunctuation_PreservesCharacters()
    {
        var detector = new FizzBuzzDetector();
        var input = "One... Two--- Three!!!";

        var result = detector.GetOverLappings(input);

        Assert.Equal("One... Two--- Fizz!!!", result.Output);
        Assert.Equal(1, result.Count);
    }
    
    [Fact]
    public void GetOverLappings_NumericTokens_CountsAsWords()
    {
        var detector = new FizzBuzzDetector();
        var input = "123 456 789";

        var result = detector.GetOverLappings(input);

        Assert.Equal("123 456 Fizz", result.Output);
        Assert.Equal(1, result.Count);
    }
    [Fact]
    public void GetOverLappings_AlphanumericToken_CountsAsOneWord()
    {
        var detector = new FizzBuzzDetector();
        var input = "A1 B2 C3";

        var result = detector.GetOverLappings(input);

        Assert.Equal("A1 B2 Fizz", result.Output);
        Assert.Equal(1, result.Count);
    }
}
