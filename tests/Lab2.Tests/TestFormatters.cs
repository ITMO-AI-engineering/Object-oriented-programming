using Itmo.ObjectOrientedProgramming.Lab2.Formatters;
using Itmo.ObjectOrientedProgramming.Lab2.Models;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class TestFormatters
{
    [Fact]
    public void ConsoleMessageFormatter_ShouldFormatHeaderCorrectly()
    {
        // Arrange
        var formatter = new ConsoleMessageFormatter();
        string header = "Test Header";

        // Act
        string result = formatter.FormatHeader(header);

        // Assert
        Assert.Contains(header, result, StringComparison.Ordinal);
        Assert.Contains("--------------------------------", result, StringComparison.Ordinal);
    }

    [Fact]
    public void ConsoleMessageFormatter_ShouldFormatBodyCorrectly()
    {
        // Arrange
        var formatter = new ConsoleMessageFormatter();
        string body = "Test Body";

        // Act
        string result = formatter.FormatBody(body);

        // Assert
        Assert.Equal(body, result);
    }

    [Fact]
    public void ConsoleMessageFormatter_ShouldFormatMessageCorrectly()
    {
        // Arrange
        var formatter = new ConsoleMessageFormatter();
        var message = new Message("Test Header", "Test Body", MessageImportanceLevel.High);

        // Act
        string result = formatter.FormatMessage(message);

        // Assert
        Assert.Contains("Test Header", result, StringComparison.Ordinal);
        Assert.Contains("Test Body", result, StringComparison.Ordinal);
        Assert.Contains("HIGH", result, StringComparison.Ordinal);
        Assert.Contains("Importance:", result, StringComparison.Ordinal);
    }

    [Fact]
    public void FileMessageFormatter_ShouldFormatHeaderCorrectly()
    {
        // Arrange
        var formatter = new FileMessageFormatter();
        string header = "Test Header";

        // Act
        string result = formatter.FormatHeader(header);

        // Assert
        Assert.Equal($"# {header}", result);
    }

    [Fact]
    public void FileMessageFormatter_ShouldFormatMessageCorrectly()
    {
        // Arrange
        var formatter = new FileMessageFormatter();
        var message = new Message("Test Header", "Test Body", MessageImportanceLevel.High);

        // Act
        string result = formatter.FormatMessage(message);

        // Assert
        Assert.Contains("# Test Header", result, StringComparison.Ordinal);
        Assert.Contains("Test Body", result, StringComparison.Ordinal);
        Assert.Contains("**Importance:** High", result, StringComparison.Ordinal);
        Assert.Contains("---", result, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(MessageImportanceLevel.Low, "Low")]
    [InlineData(MessageImportanceLevel.Normal, "Normal")]
    [InlineData(MessageImportanceLevel.High, "HIGH")]
    [InlineData(MessageImportanceLevel.Critical, "CRITICAL!!!")]
    public void ConsoleMessageFormatter_ShouldFormatImportanceLevelCorrectly(
        MessageImportanceLevel importanceLevel,
        string expectedText)
    {
        // Arrange
        var formatter = new ConsoleMessageFormatter();
        var message = new Message("Test", "Test", importanceLevel);

        // Act
        string result = formatter.FormatMessage(message);

        // Assert
        Assert.Contains(expectedText, result, StringComparison.Ordinal);
    }
}
