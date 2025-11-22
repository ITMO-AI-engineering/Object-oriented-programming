using Itmo.ObjectOrientedProgramming.Lab2.Decorators;
using Itmo.ObjectOrientedProgramming.Lab2.Models;
using Itmo.ObjectOrientedProgramming.Lab2.NotificationSystems;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class TestRecipients
{
    [Fact]
    public void UserRecipient_ShouldCreateWithValidUser()
    {
        // Arrange
        var user = new User("Daria Side");

        // Act
        var recipient = new UserRecipient(user);

        // Assert
        Assert.Equal("Daria Side", recipient.Name);
        Assert.NotNull(recipient);
    }

    [Fact]
    public void UserRecipient_ShouldReceiveMessage()
    {
        // Arrange
        var user = new User("Daria Side");
        var recipient = new UserRecipient(user);
        var message = new Message("Test Header", "Test Body", MessageImportanceLevel.Normal);

        // Act
        recipient.Receive(message);

        // Assert
        Assert.Single(user.ReceivedMessages);
        MessageStatus messageStatus = user.ReceivedMessages.First();
        Assert.NotNull(messageStatus);
        Assert.Equal("Test Header", messageStatus.Message.Header.Value);
    }

    [Fact]
    public void GroupRecipient_ShouldCreateWithValidRecipients()
    {
        // Arrange
        var user1 = new User("User 1");
        var user2 = new User("User 2");
        var recipient1 = new UserRecipient(user1);
        var recipient2 = new UserRecipient(user2);

        // Act
        var groupRecipient = new GroupRecipient(new[] { recipient1, recipient2 }, "Test Group");

        // Assert
        Assert.Equal("Test Group", groupRecipient.Name);
    }

    [Fact]
    public void GroupRecipient_ShouldThrowException_WhenEmpty()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new GroupRecipient(Array.Empty<IRecipient>()));
    }

    [Fact]
    public void GroupRecipient_ShouldReceiveMessage_AndDistributeToAll()
    {
        // Arrange
        var user1 = new User("User 1");
        var user2 = new User("User 2");
        var recipient1 = new UserRecipient(user1);
        var recipient2 = new UserRecipient(user2);
        var groupRecipient = new GroupRecipient(new[] { recipient1, recipient2 });
        var message = new Message("Test Header", "Test Body", MessageImportanceLevel.Normal);

        // Act
        groupRecipient.Receive(message);

        // Assert
        Assert.Single(user1.ReceivedMessages);
        Assert.Single(user2.ReceivedMessages);
    }

    [Fact]
    public void NotificationSystemRecipient_ShouldNotify_WhenSuspiciousContent()
    {
        // Arrange
        var mockNotificationSystem = new MockNotificationSystem();
        string[] suspiciousWords = new[] { "urgent", "hack" };
        var recipient = new NotificationSystemRecipient(mockNotificationSystem, suspiciousWords, "Security");
        var message = new Message("URGENT: System hack detected", "Test Body", MessageImportanceLevel.Critical);

        // Act
        recipient.Receive(message);

        // Assert
        Assert.True(mockNotificationSystem.WasNotified);
    }

    [Fact]
    public void NotificationSystemRecipient_ShouldNotNotify_WhenNoSuspiciousContent()
    {
        // Arrange
        var mockNotificationSystem = new MockNotificationSystem();
        string[] suspiciousWords = new[] { "urgent", "hack" };
        var recipient = new NotificationSystemRecipient(mockNotificationSystem, suspiciousWords, "Security");
        var message = new Message("Normal message", "Test Body", MessageImportanceLevel.Normal);

        // Act
        recipient.Receive(message);

        // Assert
        Assert.False(mockNotificationSystem.WasNotified);
    }

    [Fact]
    public void LoggingRecipientDecorator_ShouldLog_WhenReceivingMessage()
    {
        // Arrange
        var mockLogger = new MockLogger();
        var user = new User("Test User");
        var userRecipient = new UserRecipient(user);
        var decoratedRecipient = new LoggingRecipientDecorator(userRecipient, mockLogger);
        var message = new Message("Test Header", "Test Body", MessageImportanceLevel.High);

        // Act
        decoratedRecipient.Receive(message);

        // Assert
        Assert.True(mockLogger.HasLogged);
        Assert.Contains("Test Header", mockLogger.LastLogMessage ?? string.Empty, StringComparison.Ordinal);
    }

    [Fact]
    public void PriorityFilterRecipientDecorator_ShouldFilter_ByMinImportance()
    {
        // Arrange
        var user = new User("Test User");
        var userRecipient = new UserRecipient(user);
        var decoratedRecipient = new ImportanceRecipientDecorator(userRecipient, MessageImportanceLevel.High);
        var lowMessage = new Message("Low", "Body", MessageImportanceLevel.Low);
        var highMessage = new Message("High", "Body", MessageImportanceLevel.High);

        // Act
        decoratedRecipient.Receive(lowMessage);
        decoratedRecipient.Receive(highMessage);

        // Assert
        Assert.Single(user.ReceivedMessages);
        MessageStatus messageStatus = user.ReceivedMessages.First();
        Assert.NotNull(messageStatus);
        Assert.Equal("High", messageStatus.Message.Header.Value);
    }

    private class MockNotificationSystem : INotificationSystem
    {
        public bool WasNotified { get; private set; }

        public void Notify()
        {
            WasNotified = true;
        }
    }

    private class MockLogger : Itmo.ObjectOrientedProgramming.Lab2.Logging.ILogger
    {
        public bool HasLogged { get; private set; }

        public string LastLogMessage { get; private set; } = string.Empty;

        public void Log(string message)
        {
            HasLogged = true;
            LastLogMessage = message;
        }
    }
}
