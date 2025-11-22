using Itmo.ObjectOrientedProgramming.Lab2.Models;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab2.Decorators;

public class ImportanceRecipientDecorator : IRecipient
{
    private readonly IRecipient _recipient;
    private readonly MessageImportanceLevel _minImportance;

    public ImportanceRecipientDecorator(IRecipient recipient, MessageImportanceLevel minImportance)
    {
        _recipient = recipient ?? throw new ArgumentNullException(nameof(recipient));
        _minImportance = minImportance;
    }

    public string Name => _recipient.Name;

    public void Receive(Message message)
    {
        ArgumentNullException.ThrowIfNull(message);

        if (message.ImportanceLevel < _minImportance)
        {
            return;
        }

        _recipient.Receive(message);
    }
}
