namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public interface IMessageFormatter
{
    string FormatHeader(string header);

    string FormatBody(string body);
}
