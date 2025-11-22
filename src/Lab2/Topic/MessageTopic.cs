using Itmo.ObjectOrientedProgramming.Lab2.Models;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab2.Topic;

public class MessageTopic
{
    private readonly IReadOnlyCollection<IRecipient> _recipients;

    public MessageTopic(IEnumerable<IRecipient> recipients)
    {
        var recipientsList = recipients.ToList();
        if (recipientsList.Count == 0)
        {
            throw new ArgumentException("Recipients cannot be empty", nameof(recipients));
        }

        _recipients = recipientsList;
    }

    public void Send(Message message)
    {
        foreach (IRecipient recipient in _recipients)
        {
            recipient.Receive(message);
        }
    }
}
