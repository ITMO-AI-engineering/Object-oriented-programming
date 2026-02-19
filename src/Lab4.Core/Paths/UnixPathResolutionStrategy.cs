namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public sealed class UnixPathResolutionStrategy : IPathResolutionStrategy
{
    public bool IsAbsolute(string path)
    {
        return path.StartsWith('/');
    }

    public string Combine(string basePath, string relativePath)
    {
        return string.IsNullOrEmpty(basePath) || basePath == "." ? relativePath : basePath.TrimEnd('/') + "/" + relativePath;
    }

    public string BuildAbsolute(string root, string combinedPath)
    {
        var segments = new List<string>();

        string normalized = combinedPath.Replace('\\', '/');

        if (normalized.StartsWith('/'))
            normalized = normalized[1..];

        foreach (string segment in normalized.Split('/', StringSplitOptions.RemoveEmptyEntries))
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

    public bool IsInsideRoot(string root, string absolutePath)
    {
        string normalizedRoot = root.TrimEnd('/');
        string normalizedPath = absolutePath.TrimEnd('/');

        return normalizedPath == normalizedRoot || normalizedPath.StartsWith(normalizedRoot + "/", StringComparison.Ordinal);
    }
}