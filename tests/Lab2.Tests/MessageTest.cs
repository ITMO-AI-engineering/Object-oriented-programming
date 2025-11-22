using Itmo.ObjectOrientedProgramming.Lab2.Models;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class MessageTest
{
    [Fact]
    public void Message_ShouldCreateWithValidParameters()
    {
        // Arrange
        string header = "Test Header";
        string body = "Test Body";
        MessageImportanceLevel importanceLevel = MessageImportanceLevel.High;

        // Act
        var message = new Message(new MessageHeader(header), new MessageBody(body), importanceLevel);

        // Assert
        Assert.Equal(header, message.Header.Value);
        Assert.Equal(body, message.Body.Value);
        Assert.Equal(importanceLevel, message.ImportanceLevel);
    }

    [Fact]
    public void Message_ShouldThrowException_WhenHeaderIsNull()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Message(new MessageHeader("   "), new MessageBody("body"), MessageImportanceLevel.Normal));
    }

    [Fact]
    public void Message_ShouldAcceptEmptyBody()
    {
        // Arrange & Act
        var message = new Message(new MessageHeader("header"), new MessageBody(string.Empty), MessageImportanceLevel.Normal);

        // Assert
        Assert.Equal(string.Empty, message.Body.Value);
    }

    [Theory]
    [InlineData(MessageImportanceLevel.Low)]
    [InlineData(MessageImportanceLevel.Normal)]
    [InlineData(MessageImportanceLevel.High)]
    [InlineData(MessageImportanceLevel.Critical)]
    public void Message_ShouldHandleAllImportanceLevels(MessageImportanceLevel importanceLevel)
    {
        // Arrange
        string header = "Test Header";
        string body = "Test Body";

        // Act
        var message = new Message(new MessageHeader(header), new MessageBody(body), importanceLevel);

        // Assert
        Assert.Equal(importanceLevel, message.ImportanceLevel);
    }

    [Fact]
    public void Message_ShouldHaveCorrectHeaderAndBody()
    {
        // Arrange
        var message = new Message(new MessageHeader("Test Header"), new MessageBody("Test Body"), MessageImportanceLevel.High);

        // Act & Assert
        Assert.Equal("Test Header", message.Header.Value);
        Assert.Equal("Test Body", message.Body.Value);
        Assert.Equal(MessageImportanceLevel.High, message.ImportanceLevel);
    }
}
