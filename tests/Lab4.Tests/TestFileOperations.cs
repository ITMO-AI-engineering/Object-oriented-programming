using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class TestFileOperations
{
    [Fact]
    public void FileDeleteCommand_ShouldExecuteWithoutError()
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
            CommandParsingResult parseResult = parser.Parse("file delete test.txt");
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
    public void FileCopyCommand_ShouldExecuteWithoutError()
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
            CommandParsingResult parseResult = parser.Parse("file copy source.txt subdir");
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
    public void FileMoveCommand_ShouldExecuteWithoutError()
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
            CommandParsingResult parseResult = parser.Parse("file move source.txt subdir");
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
    public void FileRenameCommand_ShouldExecuteWithoutError()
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
            CommandParsingResult parseResult = parser.Parse("file rename old.txt new.txt");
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