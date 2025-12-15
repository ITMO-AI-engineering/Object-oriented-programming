using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.IO;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

public class SessionContext
{
    public SessionContext(IInput input, IOutput output)
    {
        Input = input;
        Output = output;
    }

    public IInput Input { get; }

    public IOutput Output { get; }

    public IFileSystem? FileSystem { get; private set; }

    public AbsolutePath? Root { get; private set; }

    public string? CurrentLocalPath { get; private set; }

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
        CurrentLocalPath = null;
    }

    public void SetLocalPath(string localPath)
    {
        CurrentLocalPath = string.IsNullOrWhiteSpace(localPath) ? "." : localPath;
    }
}