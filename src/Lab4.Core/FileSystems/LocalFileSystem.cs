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

    public FileOperationResult MoveFile(string sourceAbsolutePath, string destinationDirectoryAbsolutePath)
    {
        if (!File.Exists(sourceAbsolutePath))
            return new FileOperationResult.NotFound();

        if (!Directory.Exists(destinationDirectoryAbsolutePath))
            return new FileOperationResult.NotFound();

        string destinationPath = Path.Combine(destinationDirectoryAbsolutePath, Path.GetFileName(sourceAbsolutePath));

        if (File.Exists(destinationPath))
            return new FileOperationResult.NameCollision();

        File.Move(sourceAbsolutePath, destinationPath);
        return new FileOperationResult.Success();
    }

    public FileOperationResult CopyFile(string sourceAbsolutePath, string destinationDirectoryAbsolutePath)
    {
        if (!File.Exists(sourceAbsolutePath))
            return new FileOperationResult.NotFound();

        if (!Directory.Exists(destinationDirectoryAbsolutePath))
            return new FileOperationResult.NotFound();

        string destinationPath = Path.Combine(destinationDirectoryAbsolutePath, Path.GetFileName(sourceAbsolutePath));

        if (File.Exists(destinationPath))
            return new FileOperationResult.NameCollision();

        File.Copy(sourceAbsolutePath, destinationPath);
        return new FileOperationResult.Success();
    }

    public FileOperationResult DeleteFile(string absolutePath)
    {
        if (!File.Exists(absolutePath))
            return new FileOperationResult.NotFound();

        File.Delete(absolutePath);
        return new FileOperationResult.Success();
    }

    public FileOperationResult RenameFile(string absolutePath, string newName)
    {
        if (!File.Exists(absolutePath))
            return new FileOperationResult.NotFound();

        string directory = Path.GetDirectoryName(absolutePath) ?? string.Empty;

        string destinationPath = Path.Combine(directory, newName);

        if (File.Exists(destinationPath))
            return new FileOperationResult.NameCollision();

        File.Move(absolutePath, destinationPath);
        return new FileOperationResult.Success();
    }
}
