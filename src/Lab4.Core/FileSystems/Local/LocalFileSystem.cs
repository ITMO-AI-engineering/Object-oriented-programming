using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Entries;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Local;

public sealed class LocalFileSystem : IFileSystem
{
    private readonly string _rootPath;

    public LocalFileSystem(string rootPath)
    {
        _rootPath = rootPath;
    }

    public bool DirectoryExists(string path)
    {
        return Directory.Exists(path);
    }

    public bool FileExists(string path)
    {
        return File.Exists(path);
    }

    public IEnumerable<IFileSystemEntry> EnumerateDirectory(string path)
    {
        foreach (string dir in Directory.EnumerateDirectories(path))
            yield return new DirectoryEntry(Path.GetFileName(dir), dir);

        foreach (string file in Directory.EnumerateFiles(path))
            yield return new FileEntry(Path.GetFileName(file), Path.GetFileName(file));
    }

    public IFileSystemEntry GetEntry(string path)
    {
        if (Directory.Exists(path))
            return new DirectoryEntry(Path.GetFileName(path), path);

        if (File.Exists(path))
            return new FileEntry(Path.GetFileName(path), path);

        throw new InvalidOperationException();
    }

    public string ReadAllText(string path)
    {
        string safePath = NormalizeAndValidate(path);
        return File.ReadAllText(safePath);
    }

    public void MoveFile(string source, string destDir)
    {
        File.Move(source, Path.Combine(destDir, Path.GetFileName(source)));
    }

    public void CopyFile(string source, string destDir)
    {
        File.Copy(source, Path.Combine(destDir, Path.GetFileName(source)));
    }

    public void DeleteFile(string path)
    {
        File.Delete(path);
    }

    public void RenameFile(string path, string newName)
    {
        string? directory = Path.GetDirectoryName(path);

        string destinationPath =
            Path.Combine(directory ?? string.Empty, newName);

        File.Move(path, destinationPath);
    }

    private string NormalizeAndValidate(string path)
    {
        string fullPath = Path.GetFullPath(path);
        string fullRoot = Path.GetFullPath(_rootPath);

        if (!fullPath.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Access outside of root");

        return fullPath;
    }
}