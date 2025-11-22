using Itmo.ObjectOrientedProgramming.Lab2.NotificationSystems;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class MockNotificationSystem : INotificationSystem
{
    public bool WasNotified { get; private set; }

    public void Notify()
    {
        WasNotified = true;
    }
}