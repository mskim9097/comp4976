using FizzBuzzLibrary;

namespace FizzBuzzTests;

public class FizzBuzzTests
{
    [Fact]
    public void Given2Result2()
    {
        FizzBuzz fb = new FizzBuzz();
        Assert.Equal("2", fb.GetResult(2));
    }

    [Fact]
    public void Given3Result()
    {
        FizzBuzz fb = new FizzBuzz();
        Assert.Equal("Fizz", fb.GetResult(3));
    }

    [Fact]
    public void Given4Result4()
    {
        FizzBuzz fb = new FizzBuzz();
        Assert.Equal("4", fb.GetResult(4));
    }

    [Fact]
    public void Given5ResultBuzz()
    {
        FizzBuzz fb = new FizzBuzz();
        Assert.Equal("Buzz", fb.GetResult(5));
    }

    [Fact]
    public void Given15ResultFizzBuzz()
    {
        FizzBuzz fb = new FizzBuzz();
        Assert.Equal("FizzBuzz", fb.GetResult(15));
    }

    [Fact]
    public void GivenMoreThan1000ThrowException()
    {
        FizzBuzz fb = new FizzBuzz();
        Action act = () => fb.GetResult(1001);
        Assert.Throws<Exception>(act);
    }

    [Fact]
    public void GivenLessThan0ThrowException()
    {
        FizzBuzz fb = new FizzBuzz();
        Action act = () => fb.GetResult(-1);
        Assert.Throws<Exception>(act);
    }

    [Fact]
    public void Given1000ResultBuzz()
    {
        FizzBuzz fb = new FizzBuzz();
        Assert.Equal("Buzz", fb.GetResult(1000));
    }

    [Fact]
    public void Given0ResultFizzBuzz()
    {
        FizzBuzz fb = new FizzBuzz();
        Assert.Equal("FizzBuzz", fb.GetResult(0));
    }

    [Theory]
    [InlineData("Fizz")]
    [InlineData("Buzz")]
    [InlineData("FizzBuzz")]
    public void GivenStringContainingFizzOrBuzzReturnsSameString(string input)
    {
        FizzBuzz fb = new FizzBuzz();
        Assert.Equal(input, fb.GetResult(input));
    }

    [Fact]
    public void GivenStringWithoutFizzOrBuzzThrowArgumentException()
    {
        FizzBuzz fb = new FizzBuzz();
        Action act = () => fb.GetResult("hello");
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void GivenNonIntNonStringThrowArgumentException()
    {
        FizzBuzz fb = new FizzBuzz();
        Action act = () => fb.GetResult(3.5);
        Assert.Throws<ArgumentException>(act);
    }
}
