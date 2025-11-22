using Itmo.ObjectOrientedProgramming.Lab2.Formatters;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class FormattingArchiver : IArchiver
{
    private readonly IMessageFormatter _formatter;
    private readonly List<string> _formattedMessages = new();

    public FormattingArchiver(IMessageFormatter formatter)
    {
        _formatter = formatter;
    }

    public void Archive(Message message)
    {
        string formattedHeader = _formatter.FormatHeader(message.Header.Value);
        string formattedBody = _formatter.FormatBody(message.Body.Value);
        _formattedMessages.Add($"{formattedHeader}\n{formattedBody}");
    }
}
