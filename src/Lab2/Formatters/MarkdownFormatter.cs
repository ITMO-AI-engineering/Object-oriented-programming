namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public class MarkdownFormatter : IMessageFormatter
{
    private readonly IMessageFormatter _decoratee;

    public MarkdownFormatter(IMessageFormatter decoratee)
    {
        _decoratee = decoratee;
    }

    public string FormatHeader(string header)
    {
        return _decoratee.FormatHeader($"# {header}");
    }

    public string FormatBody(string body)
    {
        return _decoratee.FormatBody(body);
    }
}