namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

public class LocalFileSystem : IFileSystem
{
    public bool DirectoryExists(string absolutePath)
    {
        return Directory.Exists(absolutePath);
    }

    public bool FileExists(string absolutePath)
    {
        return File.Exists(absolutePath);
    }

    public IEnumerable<FileSystemEntry> EnumerateDirectory(string absolutePath)
    {
        foreach (string directory in Directory.EnumerateDirectories(absolutePath))
        {
            yield return new DirectoryEntry(Path.GetFileName(directory), directory);
        }

        foreach (string file in Directory.EnumerateFiles(absolutePath))
        {
            yield return new FileEntry(Path.GetFileName(file), file);
        }
    }

    public string ReadAllText(string absolutePath)
    {
        return File.ReadAllText(absolutePath);
    }

    public void MoveFile(string sourcePath, string destinationDirectoryPath)
    {
        string destinationPath = Path.Combine(destinationDirectoryPath, Path.GetFileName(sourcePath));
        File.Move(sourcePath, destinationPath);
    }

    public void CopyFile(string sourcePath, string destinationDirectoryPath)
    {
        string destinationPath = Path.Combine(destinationDirectoryPath, Path.GetFileName(sourcePath));
        File.Copy(sourcePath, destinationPath);
    }

    public void DeleteFile(string absolutePath)
    {
        File.Delete(absolutePath);
    }

    public void RenameFile(string absolutePath, string newName)
    {
        string? directory = Path.GetDirectoryName(absolutePath);
        string destinationPath = Path.Combine(directory ?? string.Empty, newName);
        File.Move(absolutePath, destinationPath);
    }
}