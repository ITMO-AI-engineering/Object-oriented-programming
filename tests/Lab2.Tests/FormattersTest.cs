using Itmo.ObjectOrientedProgramming.Lab2.Formatters;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class FormattersTest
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
        Assert.Equal(header, result);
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
        string header = "Test Header";
        string body = "Test Body";

        // Act
        string headerResult = formatter.FormatHeader(header);
        string bodyResult = formatter.FormatBody(body);

        // Assert
        Assert.Equal(header, headerResult);
        Assert.Equal(body, bodyResult);
    }

    [Fact]
    public void FileMessageFormatter_ShouldFormatHeaderCorrectly()
    {
        // Arrange
        string tempFile = Path.GetTempFileName();
        var formatter = new FileMessageFormatter(tempFile);
        string header = "Test Header";

        // Act
        string result = formatter.FormatHeader(header);

        // Assert
        Assert.Equal(header, result);
        File.Delete(tempFile);
    }

    [Fact]
    public void FileMessageFormatter_ShouldFormatBodyCorrectly()
    {
        // Arrange
        string tempFile = Path.GetTempFileName();
        var formatter = new FileMessageFormatter(tempFile);
        string body = "Test Body";

        // Act
        string result = formatter.FormatBody(body);

        // Assert
        Assert.Equal(body, result);
        File.Delete(tempFile);
    }
}
