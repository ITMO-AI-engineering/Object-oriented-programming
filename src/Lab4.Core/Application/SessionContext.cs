using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.IO;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

public class SessionContext()
{
    public IFileSystem? FileSystem { get; private set; }

    public AbsolutePath? Root { get; private set; }

    public string CurrentLocalPath { get; private set; } = string.Empty;

    public IOutput Output { get; set; } = new ConsoleOutput();

    public void Connect(IFileSystem fileSystem, AbsolutePath root)
    {
        FileSystem = fileSystem;
        Root = root;
        CurrentLocalPath = string.Empty;
    }

    public void Disconnect()
    {
        FileSystem = null;
        Root = null;
        CurrentLocalPath = string.Empty;
    }

    public void SetLocalPath(string localPath)
    {
        CurrentLocalPath = localPath;
    }
}
