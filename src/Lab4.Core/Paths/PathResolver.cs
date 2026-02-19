using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public sealed class PathResolver
{
    private readonly IFileSystem _fileSystem;
    private readonly IPathResolutionStrategy _strategy;

    public PathResolver(IFileSystem fileSystem)
        : this(fileSystem, new UnixPathResolutionStrategy())
    {
    }

    private PathResolver(IFileSystem fileSystem, IPathResolutionStrategy strategy)
    {
        _fileSystem = fileSystem;
        _strategy = strategy;
    }

    public PathResolutionResult ResolveDirectory(AbsolutePath root, string currentLocalPath, string rawPath)
    {
        AbsolutePathResult abs = ResolveAbsolute(root, currentLocalPath, rawPath);
        if (abs is AbsolutePathResult.Invalid) return new PathResolutionResult.InvalidPath();
        var ok = (AbsolutePathResult.Success)abs;

        return !_strategy.IsInsideRoot(root.Value, ok.Path.Value)
            ? new PathResolutionResult.OutsideRoot()
            : !_fileSystem.DirectoryExists(ok.Path.Value) ? new PathResolutionResult.NotFound() : new PathResolutionResult.Success(ok.Path);
    }

    public PathResolutionResult ResolveFile(AbsolutePath root, string currentLocalPath, string rawPath, bool mustExist)
    {
        AbsolutePathResult abs = ResolveAbsolute(root, currentLocalPath, rawPath);
        if (abs is AbsolutePathResult.Invalid) return new PathResolutionResult.InvalidPath();
        var ok = (AbsolutePathResult.Success)abs;

        return !_strategy.IsInsideRoot(root.Value, ok.Path.Value)
            ? new PathResolutionResult.OutsideRoot()
            : mustExist && !_fileSystem.FileExists(ok.Path.Value)
            ? new PathResolutionResult.NotFound()
            : new PathResolutionResult.Success(ok.Path);
    }

    public LocalPathResult ToLocalPath(AbsolutePath root, AbsolutePath absolute)
    {
        string rootNorm = root.Value.TrimEnd('/');
        if (rootNorm.Length == 0) rootNorm = "/";

        if (!_strategy.IsInsideRoot(rootNorm, absolute.Value))
            return new LocalPathResult.OutsideRoot();

        if (absolute.Value == rootNorm)
            return new LocalPathResult.Success(".");

        string prefix = rootNorm == "/" ? "/" : rootNorm + "/";
        string local = absolute.Value.StartsWith(prefix, StringComparison.Ordinal)
            ? absolute.Value[prefix.Length..]
            : ".";

        return new LocalPathResult.Success(string.IsNullOrWhiteSpace(local) ? "." : local);
    }

    private AbsolutePathResult ResolveAbsolute(AbsolutePath root, string currentLocalPath, string rawPath)
    {
        string baseLocal = string.IsNullOrWhiteSpace(currentLocalPath) ? "." : currentLocalPath;

        string combined = _strategy.IsAbsolute(rawPath)
            ? rawPath
            : _strategy.Combine(baseLocal, rawPath);

        string full = _strategy.BuildAbsolute(root.Value, combined);
        return AbsolutePath.TryCreate(full);
    }
}