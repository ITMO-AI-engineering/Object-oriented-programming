using Itmo.ObjectOrientedProgramming.Lab2.Logging;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class LoggingRecipientDecorator : IRecipient
{
    private readonly IRecipient _recipient;
    private readonly ILogger _logger;

    public LoggingRecipientDecorator(IRecipient recipient, ILogger logger)
    {
        _recipient = recipient;
        _logger = logger;
    }

    public void Receive(Message message)
    {
        _recipient.Receive(message);
        _logger.Log($"Receiving message '{message.Header.Value}' + importance level {message.ImportanceLevel}");
    }
}
