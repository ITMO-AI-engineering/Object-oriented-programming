namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public class AbsolutePath
{
    public static (bool Success, AbsolutePath Path, string Error) TryCreate(string value)
    {
        string fullPath = Path.GetFullPath(value);
        return (true, new AbsolutePath(fullPath), string.Empty);
    }

    public AbsolutePath(string value)
    {
        Value = Normalize(value);
    }

    public string Value { get; }

    public override string ToString() => Value;

    private static string Normalize(string value)
    {
        string normalized = value.Replace('\\', '/');
        while (normalized.Contains("//", StringComparison.Ordinal))
            normalized = normalized.Replace("//", "/", StringComparison.Ordinal);

        return normalized;
    }
}
