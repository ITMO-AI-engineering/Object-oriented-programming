using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

public class ApplicationContext
{
    public string CurrentLocalPath { get; private set; } = string.Empty;

    public bool IsConnected { get; private set; }

    public void Connect(IFileSystem fileSystem, AbsolutePath root)
    {
        CurrentLocalPath = ".";
        IsConnected = true;
    }

    public void Disconnect()
    {
        IsConnected = false;
    }

    public void SetLocalPath(string localPath)
    {
        CurrentLocalPath = localPath;
    }
}