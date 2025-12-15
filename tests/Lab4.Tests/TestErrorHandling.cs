using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class TestErrorHandling
{
    [Fact]
    public void DeleteFile_WithNonExistentFile_ShouldExecuteWithoutError()
    {
        // Arrange
        string basePath = CreateTempDirectory();
        var output = new MockOutput();
        var input = new MockInput();
        var context = new SessionContext(input, output);
        var fileSystem = new LocalFileSystem();
        var factory = new CommandHandlerChainFactory();
        var parser = new CommandParser(factory.Create());

        try
        {
            AbsolutePathResult pathResult = AbsolutePath.TryCreate(basePath);
            if (pathResult is not AbsolutePathResult.Success successPath)
                throw new InvalidOperationException("Failed to create path");

            context.Connect(fileSystem, successPath.Path);

            // Act
            CommandParsingResult parseResult = parser.Parse("file delete nonexistent.txt");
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
    public void UnknownCommand_ShouldReturnFailure()
    {
        // Arrange
        var factory = new CommandHandlerChainFactory();
        var parser = new CommandParser(factory.Create());

        // Act
        CommandParsingResult parseResult = parser.Parse("unknown command");

        // Assert
        Assert.IsType<CommandParsingResult.Failure>(parseResult);
    }

    private string CreateTempDirectory()
    {
        string tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempPath);
        return tempPath;
    }
}