namespace Itmo.ObjectOrientedProgramming.Lab2.Formatters;

public class FileMessageFormatter : IMessageFormatter
{
    private const FileMode AppendFile = FileMode.Append;

    private readonly string _filePath;

    public FileMessageFormatter(string filePath)
    {
        _filePath = filePath;
    }

    public string FormatHeader(string header)
    {
        _ = AppendFile;
        File.AppendAllText(_filePath, header + Environment.NewLine);
        return header;
    }

    public string FormatBody(string body)
    {
        _ = AppendFile;
        File.AppendAllLines(_filePath, new[] { body });
        return body;
    }
}