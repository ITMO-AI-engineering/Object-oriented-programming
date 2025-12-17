namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public class AbsolutePath
{
    public AbsolutePath(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static AbsolutePathResult TryCreate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new AbsolutePathResult.InvalidPath("Path cannot be empty");

        if (!value.StartsWith('/'))
            return new AbsolutePathResult.InvalidPath("Path must be absolute and start with '/'");

        string normalized = Normalize(value);
        return new AbsolutePathResult.Success(new AbsolutePath(normalized));
    }

    public override string ToString()
    {
        return Value;
    }

    private static string Normalize(string value)
    {
        string normalized = value.Replace('\\', '/');

        while (normalized.Contains("//", StringComparison.Ordinal))
            normalized = normalized.Replace("//", "/", StringComparison.Ordinal);

        return normalized;
    }
}