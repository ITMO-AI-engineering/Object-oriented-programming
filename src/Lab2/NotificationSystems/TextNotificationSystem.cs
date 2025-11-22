namespace Itmo.ObjectOrientedProgramming.Lab2.NotificationSystems;

public class TextNotificationSystem : INotificationSystem
{
    private readonly string _message;

    public TextNotificationSystem(string? message)
    {
        _message = string.IsNullOrWhiteSpace(message) ? "Suspicious content!" : message;
    }

    public void Notify()
    {
        Console.WriteLine(_message);
    }
}