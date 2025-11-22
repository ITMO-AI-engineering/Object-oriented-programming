using Itmo.ObjectOrientedProgramming.Lab2.Models;
using Itmo.ObjectOrientedProgramming.Lab2.NotificationSystems;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class NotificationSystemRecipient : IRecipient
{
    private readonly INotificationSystem _notificationSystem;

    private readonly List<string> _suspiciousWords;

    public NotificationSystemRecipient(
        INotificationSystem notificationSystem,
        IEnumerable<string> suspiciousWords,
        string name)
    {
        _notificationSystem = notificationSystem;
        _suspiciousWords = suspiciousWords?.Select(w => w.ToLowerInvariant()).ToList() ?? new List<string>();
        Name = name;
    }

    public string Name { get; }

    public void Receive(Message message)
    {
        if (HasSuspiciousContent(message))
        {
            _notificationSystem.Notify();
        }
    }

    private bool HasSuspiciousContent(Message message)
    {
        string textToCheck = (message.Header.Value + " " + message.Body.Value).ToLowerInvariant();
        return _suspiciousWords.Any(word => textToCheck.Contains(word, StringComparison.Ordinal));
    }
}
