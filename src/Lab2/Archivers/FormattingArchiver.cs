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

    public IReadOnlyCollection<string> FormattedMessages => _formattedMessages;

    public void Archive(Message message)
    {
        string formattedMessage = _formatter.FormatMessage(message);
        _formattedMessages.Add(formattedMessage);
    }
}
