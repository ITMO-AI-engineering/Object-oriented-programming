using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class TestConsoleInterface
{
    [Fact]
    public void TreeListCommand_ShouldExecuteWithoutError()
    {
        // Arrange
        string basePath = CreateTempDirectory();
        var output = new MockOutput();
        var context = new SessionContext { Output = output };
        var fileSystem = new LocalFileSystem();
        var factory = new CommandHandlerChainFactory();
        var parser = new CommandParser(factory.Create());

        try
        {
            (bool _, AbsolutePath root, string _) = AbsolutePath.TryCreate(basePath);
            if (root is null) throw new InvalidOperationException("Failed to create path");
            context.Connect(fileSystem, root);

            // Act
            CommandParsingResult parseResult = parser.Parse("tree list");
            var success = (CommandParsingResult.Success)parseResult;
            success.Command.Execute(context);

            // Assert
            Assert.NotNull(context.FileSystem);
        }
        finally
        {
            Directory.Delete(basePath, true);
        }
    }

    [Fact]
    public void FileShowCommand_ShouldExecuteWithoutError()
    {
        // Arrange
        string basePath = CreateTempDirectory();
        string filePath = Path.Combine(basePath, "file.txt");
        File.WriteAllText(filePath, "test content");
        var output = new MockOutput();
        var context = new SessionContext { Output = output };
        var fileSystem = new LocalFileSystem();
        var factory = new CommandHandlerChainFactory();
        var parser = new CommandParser(factory.Create());

        try
        {
            (bool _, AbsolutePath root, string _) = AbsolutePath.TryCreate(basePath);
            if (root is null) throw new InvalidOperationException("Failed to create path");
            context.Connect(fileSystem, root);

            // Act
            CommandParsingResult parseResult = parser.Parse("file show file.txt");
            var success = (CommandParsingResult.Success)parseResult;
            success.Command.Execute(context);

            // Assert
            Assert.NotNull(context.FileSystem);
        }
        finally
        {
            Directory.Delete(basePath, true);
        }
    }

    private string CreateTempDirectory()
    {
        string tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempPath);
        return tempPath;
    }
}