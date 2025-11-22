namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public interface IRecipient
{
    string Name { get; }

    void Receive(Models.Message message);
}
