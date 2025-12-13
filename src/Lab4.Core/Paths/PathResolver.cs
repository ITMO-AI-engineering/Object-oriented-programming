using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public class PathResolver
{
    private readonly IFileSystem _fileSystem;

    public PathResolver(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    public PathResolutionResult ResolveDirectory(AbsolutePath root, string? currentLocalPath, string rawPath)
    {
        (bool success, AbsolutePath? absolute, string? error) = ResolveInternal(root, currentLocalPath, rawPath);
        if (!success || absolute is null)
            return new PathResolutionResult.InvalidPath(error ?? "Invalid path");

        if (!_fileSystem.DirectoryExists(absolute.Value))
            return new PathResolutionResult.DirectoryNotFound("Directory does not exist");

        return new PathResolutionResult.Success(absolute);
    }

    public PathResolutionResult ResolveFile(AbsolutePath root, string? currentLocalPath, string rawPath)
    {
        (bool success, AbsolutePath? absolute, string? error) = ResolveInternal(root, currentLocalPath, rawPath);
        if (!success || absolute is null)
            return new PathResolutionResult.InvalidPath(error ?? "Invalid path");

        if (!IsInsideRoot(root.Value, absolute.Value))
            return new PathResolutionResult.OutsideRoot("Path is outside connection root");

        return new PathResolutionResult.Success(absolute);
    }

    public LocalPathResult ToLocalPath(AbsolutePath root, AbsolutePath path)
    {
        string prefix = root.Value.TrimEnd('/') + "/";
        if (path.Value == root.Value)
            return new LocalPathResult.Success(".");

        if (!path.Value.StartsWith(prefix, System.StringComparison.Ordinal))
            return new LocalPathResult.OutsideRoot("Path is outside root");

        string local = path.Value[prefix.Length..];
        return new LocalPathResult.Success(local.Length == 0 ? "." : local);
    }

    private static (bool Success, AbsolutePath? Path, string? Error) ResolveInternal(AbsolutePath root, string? currentLocalPath, string rawPath)
    {
        string basePath = string.IsNullOrWhiteSpace(currentLocalPath) ? "." : currentLocalPath;
        string combined = IsAbsolute(rawPath) ? rawPath : Combine(basePath, rawPath);
        string full = BuildAbsolute(root.Value, combined);

        return AbsolutePath.TryCreate(full);
    }

    private static bool IsAbsolute(string path) => path.StartsWith('/');

    private static string Combine(string basePath, string relative)
    {
        return basePath.TrimEnd('/') + "/" + relative;
    }

    private static string BuildAbsolute(string root, string relative)
    {
        string trimmed = relative.Replace('\\', '/');
        if (trimmed.StartsWith('/'))
            trimmed = trimmed[1..];

        var segments = new System.Collections.Generic.List<string>();

        foreach (string segment in trimmed.Split('/', System.StringSplitOptions.RemoveEmptyEntries))
        {
            if (segment == ".")
                continue;

            if (segment == "..")
            {
                if (segments.Count > 0)
                    segments.RemoveAt(segments.Count - 1);

                continue;
            }

            segments.Add(segment);
        }

        string result = root.TrimEnd('/');
        foreach (string segment in segments)
            result += "/" + segment;

        return result;
    }

    private static bool IsInsideRoot(string root, string absolutePath)
    {
        string prefix = root.TrimEnd('/') + "/";
        string path = absolutePath.TrimEnd('/') + "/";

        return path.StartsWith(prefix, System.StringComparison.Ordinal);
    }
}
