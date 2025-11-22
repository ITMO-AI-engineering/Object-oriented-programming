namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public class ConsoleMessageFormatter : IMessageFormatter
{
    public string FormatHeader(string header)
    {
        Console.WriteLine(header);
        return header;
    }

    public string FormatBody(string body)
    {
        Console.WriteLine(body);
        return body;
    }
}
