namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public class Message
{
    public Message(string header, string body, MessageImportanceLevel importanceLevel)
    {
        Header = new MessageHeader(header);
        Body = new MessageBody(body);
        ImportanceLevel = importanceLevel;
    }

    public MessageHeader Header { get; }

    public MessageBody Body { get; }

    public MessageImportanceLevel ImportanceLevel { get; }
}