namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public sealed record Message(
    MessageHeader Header,
    MessageBody Body,
    MessageImportanceLevel ImportanceLevel);
