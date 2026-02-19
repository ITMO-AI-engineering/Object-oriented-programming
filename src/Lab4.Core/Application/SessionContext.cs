using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab4.Core.IO;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

public sealed class SessionContext
{
    public IFileSystem? FileSystem { get; private set; }

    public AbsolutePath? Root { get; private set; }

    public string CurrentLocalPath { get; private set; } = ".";

    public IOutput Output { get; }

    public SessionContext(IOutput output)
    {
        Output = output;
    }

    public bool IsConnected => FileSystem is not null && Root is not null;

    public void Connect(IFileSystem fileSystem, AbsolutePath root)
    {
        FileSystem = fileSystem;
        Root = root;
        CurrentLocalPath = ".";
    }

    public void Disconnect()
    {
        FileSystem = null;
        Root = null;
        CurrentLocalPath = ".";
    }

    public void SetLocalPath(string localPath)
    {
        CurrentLocalPath = localPath;
    }
}