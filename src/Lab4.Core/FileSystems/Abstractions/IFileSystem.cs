namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;

public interface IFileSystem
{
    bool DirectoryExists(string path);

    bool FileExists(string path);

    IEnumerable<IFileSystemEntry> EnumerateDirectory(string path);

    IFileSystemEntry GetEntry(string path);

    string ReadAllText(string path);

    void MoveFile(string source, string destDir);

    void CopyFile(string source, string destDir);

    void DeleteFile(string path);

    void RenameFile(string path, string newName);
}
