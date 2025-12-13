namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

public interface IFileSystem
{
    bool DirectoryExists(string absolutePath);

    IEnumerable<FileSystemEntry> EnumerateDirectory(string absolutePath);

    string ReadAllText(string absolutePath);
}
