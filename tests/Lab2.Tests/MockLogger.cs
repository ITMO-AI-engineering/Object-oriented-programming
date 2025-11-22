namespace Itmo.ObjectOrientedProgramming.Lab2.Tests;

public class MockLogger : Itmo.ObjectOrientedProgramming.Lab2.Logging.ILogger
{
    public bool HasLogged { get; private set; }

    public string LastLogMessage { get; private set; } = string.Empty;

    public void Log(string message)
    {
        HasLogged = true;
        LastLogMessage = message;
    }
}