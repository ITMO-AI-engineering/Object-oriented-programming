using Itmo.ObjectOrientedProgramming.Lab2.Models;
using Itmo.ObjectOrientedProgramming.Lab2.Recipients;

namespace Itmo.ObjectOrientedProgramming.Lab2.Topic;

public class MessageTopic
{
    private readonly IReadOnlyCollection<IRecipient> _recipients;

    public MessageTopic(string name, IEnumerable<IRecipient> recipients)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Topic empty", nameof(name));
        }

        var recipientsList = recipients.ToList();
        if (recipientsList.Count == 0)
        {
            throw new ArgumentException("Recipients cannot be empty", nameof(recipients));
        }

        Name = name;
        _recipients = recipientsList;
    }

    public string Name { get; }

    public void Send(Message message)
    {
        foreach (IRecipient recipient in _recipients)
        {
            recipient.Receive(message);
        }
    }
}