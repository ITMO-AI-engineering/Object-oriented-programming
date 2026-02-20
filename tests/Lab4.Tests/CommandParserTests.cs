using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Connection;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public sealed class CommandParserTests
{
    [Fact]
    public void Parse_ConnectWithoutMode_ReturnsConnectCommand()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("connect /root");

        // Assert
        CommandParsingResult.Success success = Assert.IsType<CommandParsingResult.Success>(result);
        Assert.IsType<ConnectCommand>(success.Command);
    }

    [Fact]
    public void Parse_ConnectWithMode_ReturnsConnectCommand()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("connect /root -m local");

        // Assert
        CommandParsingResult.Success success = Assert.IsType<CommandParsingResult.Success>(result);
        Assert.IsType<ConnectCommand>(success.Command);
    }

    [Fact]
    public void Parse_ConnectWithoutAddress_ReturnsFailure()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("connect");

        // Assert
        Assert.IsType<CommandParsingResult.Failure>(result);
    }

    [Fact]
    public void Parse_Disconnect_ReturnsDisconnectCommand()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("disconnect");

        // Assert
        CommandParsingResult.Success success = Assert.IsType<CommandParsingResult.Success>(result);
        Assert.IsType<DisconnectCommand>(success.Command);
    }

    [Fact]
    public void Parse_TreeGoto_ReturnsTreeGotoCommand()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("tree goto a/b");

        // Assert
        CommandParsingResult.Success success = Assert.IsType<CommandParsingResult.Success>(result);
        Assert.IsType<TreeGotoCommand>(success.Command);
    }

    [Fact]
    public void Parse_TreeListDefaultDepth_ReturnsTreeListCommand()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("tree list");

        // Assert
        CommandParsingResult.Success success = Assert.IsType<CommandParsingResult.Success>(result);
        Assert.IsType<TreeListCommand>(success.Command);
    }

    [Fact]
    public void Parse_TreeListWithDepth_ReturnsTreeListCommand()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("tree list -d 3");

        // Assert
        CommandParsingResult.Success success = Assert.IsType<CommandParsingResult.Success>(result);
        Assert.IsType<TreeListCommand>(success.Command);
    }

    [Fact]
    public void Parse_FileShow_ReturnsFileShowCommand()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("file show a.txt");

        // Assert
        CommandParsingResult.Success success = Assert.IsType<CommandParsingResult.Success>(result);
        Assert.IsType<FileShowCommand>(success.Command);
    }

    [Fact]
    public void Parse_FileShowWithMode_ReturnsFileShowCommand()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("file show a.txt -m console");

        // Assert
        CommandParsingResult.Success success = Assert.IsType<CommandParsingResult.Success>(result);
        Assert.IsType<FileShowCommand>(success.Command);
    }

    [Fact]
    public void Parse_FileMove_ReturnsFileMoveCommand()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("file move a.txt dir");

        // Assert
        CommandParsingResult.Success success = Assert.IsType<CommandParsingResult.Success>(result);
        Assert.IsType<FileMoveCommand>(success.Command);
    }

    [Fact]
    public void Parse_FileCopy_ReturnsFileCopyCommand()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("file copy a.txt dir");

        // Assert
        CommandParsingResult.Success success = Assert.IsType<CommandParsingResult.Success>(result);
        Assert.IsType<FileCopyCommand>(success.Command);
    }

    [Fact]
    public void Parse_FileDelete_ReturnsFileDeleteCommand()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("file delete a.txt");

        // Assert
        CommandParsingResult.Success success = Assert.IsType<CommandParsingResult.Success>(result);
        Assert.IsType<FileDeleteCommand>(success.Command);
    }

    [Fact]
    public void Parse_FileRename_ReturnsFileRenameCommand()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("file rename a.txt new.txt");

        // Assert
        CommandParsingResult.Success success = Assert.IsType<CommandParsingResult.Success>(result);
        Assert.IsType<FileRenameCommand>(success.Command);
    }

    [Fact]
    public void Parse_FileMove_WithExtraArgument_ReturnsFailure()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("file move a.txt dir extra");

        // Assert
        Assert.IsType<CommandParsingResult.Failure>(result);
    }

    [Fact]
    public void Parse_FileMove_WithoutDestination_ReturnsFailure()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("file move a.txt");

        // Assert
        Assert.IsType<CommandParsingResult.Failure>(result);
    }

    [Fact]
    public void Parse_TreeList_InvalidFlag_ReturnsFailure()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("tree list -x 3");

        // Assert
        Assert.IsType<CommandParsingResult.Failure>(result);
    }

    [Fact]
    public void Parse_TreeList_FlagWithoutValue_ReturnsFailure()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("tree list -d");

        // Assert
        Assert.IsType<CommandParsingResult.Failure>(result);
    }

    [Fact]
    public void Parse_Connect_InvalidFlag_ReturnsFailure()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("connect /root -x local");

        // Assert
        Assert.IsType<CommandParsingResult.Failure>(result);
    }

    [Fact]
    public void Parse_UnknownCommand_ReturnsFailure()
    {
        // Arrange
        CommandParser parser = CreateParser();

        // Act
        CommandParsingResult result = parser.Parse("pupupu");

        // Assert
        Assert.IsType<CommandParsingResult.Failure>(result);
    }

    private static CommandParser CreateParser()
    {
        ICommandHandler chain = CommandHandlerChainFactory.Create();
        return new CommandParser(chain);
    }
}