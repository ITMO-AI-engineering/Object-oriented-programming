using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public class ConsoleMessageFormatter : IMessageFormatter
{
    public string FormatHeader(string header)
    {
        return $"{header}\n--------------------------------";
    }

    public string FormatBody(string body)
    {
        return body;
    }

    public string FormatMessage(Message message)
    {
        string formattedHeader = FormatHeader(message.Header.Value);
        string formattedBody = FormatBody(message.Body.Value);
        string importance = FormatImportanceLevel(message.ImportanceLevel);

        return $"{formattedHeader}\n\n{formattedBody}\n\n{importance}\n\n";
    }

    private string FormatImportanceLevel(MessageImportanceLevel importanceLevel)
    {
        return importanceLevel switch
        {
            MessageImportanceLevel.Low => "Importance: Low",
            MessageImportanceLevel.Normal => "Importance: Normal",
            MessageImportanceLevel.High => "Importance: HIGH",
            MessageImportanceLevel.Critical => "Importance: CRITICAL!!!",
            _ => "Importance: Unknown",
        };
    }
}
