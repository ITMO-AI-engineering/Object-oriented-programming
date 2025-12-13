namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

public interface IFileSystem
{
    bool DirectoryExists(string absolutePath);

    bool FileExists(string absolutePath);

    IEnumerable<FileSystemEntry> EnumerateDirectory(string absolutePath);

    string ReadAllText(string absolutePath);

    void MoveFile(string sourcePath, string destinationDirectoryPath);

    void CopyFile(string sourcePath, string destinationDirectoryPath);

    void DeleteFile(string absolutePath);

    void RenameFile(string absolutePath, string newName);
}