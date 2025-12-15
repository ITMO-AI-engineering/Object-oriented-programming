using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public class PathResolver
{
    private readonly IFileSystem _fileSystem;
    private readonly IPathResolutionStrategy _strategy;

    public PathResolver(IFileSystem fileSystem)
        : this(fileSystem, new UnixPathResolutionStrategy())
    {
    }

    public PathResolver(IFileSystem fileSystem, IPathResolutionStrategy strategy)
    {
        _fileSystem = fileSystem;
        _strategy = strategy;
    }

    public PathResolutionResult ResolveDirectory(AbsolutePath root, string? currentLocalPath, string rawPath)
    {
        AbsolutePathResult internalResult = ResolveInternal(root, currentLocalPath, rawPath);

        if (internalResult is AbsolutePathResult.InvalidPath invalid)
            return new PathResolutionResult.InvalidPath(invalid.Message);

        var success = (AbsolutePathResult.Success)internalResult;
        AbsolutePath absolute = success.Path;

        if (!_strategy.IsInsideRoot(root.Value, absolute.Value))
            return new PathResolutionResult.OutsideRoot("Path is outside connection root");

        if (!_fileSystem.DirectoryExists(absolute.Value))
            return new PathResolutionResult.DirectoryNotFound("Directory does not exist");

        return new PathResolutionResult.Success(absolute);
    }

    public PathResolutionResult ResolveFile(AbsolutePath root, string? currentLocalPath, string rawPath)
    {
        AbsolutePathResult internalResult = ResolveInternal(root, currentLocalPath, rawPath);

        if (internalResult is AbsolutePathResult.InvalidPath invalid)
            return new PathResolutionResult.InvalidPath(invalid.Message);

        var success = (AbsolutePathResult.Success)internalResult;
        AbsolutePath absolute = success.Path;

        if (!_strategy.IsInsideRoot(root.Value, absolute.Value))
            return new PathResolutionResult.OutsideRoot("Path is outside connection root");

        return new PathResolutionResult.Success(absolute);
    }

    public LocalPathResult ToLocalPath(AbsolutePath root, AbsolutePath path)
    {
        string prefix = root.Value.TrimEnd('/') + "/";

        if (path.Value == root.Value)
            return new LocalPathResult.Success(".");

        if (!path.Value.StartsWith(prefix, StringComparison.Ordinal))
            return new LocalPathResult.OutsideRoot("Path is outside root");

        string local = path.Value[prefix.Length..];
        return new LocalPathResult.Success(local.Length == 0 ? "." : local);
    }

    private AbsolutePathResult ResolveInternal(AbsolutePath root, string? currentLocalPath, string rawPath)
    {
        string basePath = string.IsNullOrWhiteSpace(currentLocalPath) ? "." : currentLocalPath;
        string combined = _strategy.IsAbsolute(rawPath) ? rawPath : _strategy.Combine(basePath, rawPath);
        string full = _strategy.BuildAbsolute(root.Value, combined);
        return AbsolutePath.TryCreate(full);
    }
}