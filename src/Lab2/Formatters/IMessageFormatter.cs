using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public interface IMessageFormatter
{
    string FormatHeader(string header);

    string FormatBody(string body);

    string FormatMessage(Message message);
}
