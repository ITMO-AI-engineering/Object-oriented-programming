using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class ImportanceFilterRecipients : IRecipient
{
    private readonly IRecipient _recipient;
    private readonly MessageImportanceLevel _maxImportanceLevel;

    public ImportanceFilterRecipients(IRecipient recipient, MessageImportanceLevel maxImportanceLevel)
    {
        _recipient = recipient ?? throw new ArgumentNullException(nameof(recipient));
        _maxImportanceLevel = maxImportanceLevel;
        Name = _recipient.Name;
    }

    public string Name { get; }

    public void Receive(Message message)
    {
        ArgumentNullException.ThrowIfNull(message);

        if (message.ImportanceLevel <= _maxImportanceLevel)
        {
            _recipient.Receive(message);
        }
    }
}