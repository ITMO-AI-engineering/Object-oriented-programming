using Itmo.ObjectOrientedProgramming.Lab2.Logging;
using Itmo.ObjectOrientedProgramming.Lab2.Models;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab2.Decorators;

public class LoggingRecipientDecorator : IRecipient
{
    private readonly IRecipient _recipient;
    private readonly ILogger _logger;

    public LoggingRecipientDecorator(IRecipient recipient, ILogger logger)
    {
        _recipient = recipient ?? throw new ArgumentNullException(nameof(recipient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public string Name => _recipient.Name;

    public void Receive(Message message)
    {
        ArgumentNullException.ThrowIfNull(message);
        _logger.Log($"Receiving message '{message.Header.Value}' by recipient '{Name}' + importance level {message.ImportanceLevel}");
        _recipient.Receive(message);
    }
}
