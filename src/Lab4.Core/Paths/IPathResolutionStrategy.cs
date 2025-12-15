namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public interface IPathResolutionStrategy
{
    bool IsAbsolute(string path);

    string Combine(string basePath, string relativePath);

    string BuildAbsolute(string root, string relativePath);

    bool IsInsideRoot(string root, string absolutePath);
}