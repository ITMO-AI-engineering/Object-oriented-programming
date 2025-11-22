namespace Itmo.ObjectOrientedProgramming.Lab2.NotificationSystems;

public class TextNotificationSystem : INotificationSystem
{
    private readonly string _message;

    public TextNotificationSystem(string message = "Suspicious content!")
    {
        _message = message;
    }

    public void Notify()
    {
        Console.WriteLine(_message);
    }
}