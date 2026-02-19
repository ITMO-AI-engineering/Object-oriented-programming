using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;

public sealed class AbsolutePath
{
    private AbsolutePath(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static AbsolutePathResult TryCreate(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return new AbsolutePathResult.Invalid();

        string normalized = Normalize(raw);

        return !normalized.StartsWith('/')
            ? new AbsolutePathResult.Invalid()
            : new AbsolutePathResult.Success(new AbsolutePath(normalized));
    }

    public override string ToString()
    {
        return Value;
    }

    private static string Normalize(string value)
    {
        string s = value.Replace('\\', '/');

        while (s.Contains("//", StringComparison.Ordinal))
            s = s.Replace("//", "/", StringComparison.Ordinal);

        if (s.Length > 1 && s.EndsWith('/'))
            s = s.TrimEnd('/');

        return s;
    }
}
