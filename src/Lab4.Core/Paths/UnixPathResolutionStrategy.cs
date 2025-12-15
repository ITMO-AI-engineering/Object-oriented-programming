namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public class UnixPathResolutionStrategy : IPathResolutionStrategy
{
    public bool IsAbsolute(string path)
    {
        return path.StartsWith('/');
    }

    public string Combine(string basePath, string relativePath)
    {
        return basePath.TrimEnd('/') + "/" + relativePath;
    }

    public string BuildAbsolute(string root, string relativePath)
    {
        string trimmed = relativePath.Replace('\\', '/');
        if (trimmed.StartsWith('/'))
            trimmed = trimmed[1..];

        List<string> segments = new();

        foreach (string segment in trimmed.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (segment == ".") continue;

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

        if (normalizedPath == normalizedRoot)
            return true;

        string prefix = normalizedRoot + "/";
        return normalizedPath.StartsWith(prefix, StringComparison.Ordinal);
    }
}