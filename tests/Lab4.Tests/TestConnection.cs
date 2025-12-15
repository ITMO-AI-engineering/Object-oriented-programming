using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class TestConnection
{
    [Fact]
    public void Connect_WithValidPath_ShouldConnectSuccessfully()
    {
        // Arrange
        string basePath = CreateTempDirectory();
        var output = new MockOutput();
        var input = new MockInput();
        var context = new SessionContext(input, output);
        var fileSystem = new LocalFileSystem();

        try
        {
            // Act
            AbsolutePathResult pathResult = AbsolutePath.TryCreate(basePath);
            if (pathResult is not AbsolutePathResult.Success successPath)
                throw new InvalidOperationException("Failed to create path");

            context.Connect(fileSystem, successPath.Path);

            // Assert
            Assert.NotNull(context.FileSystem);
            Assert.NotNull(context.ConnectionRoot);
            Assert.Equal(Path.GetFullPath(basePath).Replace('\\', '/'), context.ConnectionRoot.Value);
        }
        finally
        {
            Directory.Delete(basePath, true);
        }
    }

    [Fact]
    public void Disconnect_ShouldDisconnectSuccessfully()
    {
        // Arrange
        string basePath = CreateTempDirectory();
        var output = new MockOutput();
        var input = new MockInput();
        var context = new SessionContext(input, output);
        var fileSystem = new LocalFileSystem();

        try
        {
            AbsolutePathResult pathResult = AbsolutePath.TryCreate(basePath);
            if (pathResult is not AbsolutePathResult.Success successPath)
                throw new InvalidOperationException("Failed to create path");

            context.Connect(fileSystem, successPath.Path);

            // Act
            context.Disconnect();

            // Assert
            Assert.Null(context.FileSystem);
            Assert.Null(context.ConnectionRoot);
        }
        finally
        {
            Directory.Delete(basePath, true);
        }
    }

    [Fact]
    public void Connect_AfterDisconnect_ShouldReconnect()
    {
        // Arrange
        string basePath1 = CreateTempDirectory();
        string basePath2 = CreateTempDirectory();
        var output = new MockOutput();
        var input = new MockInput();
        var context = new SessionContext(input, output);
        var fileSystem = new LocalFileSystem();

        try
        {
            AbsolutePathResult pathResult1 = AbsolutePath.TryCreate(basePath1);
            if (pathResult1 is not AbsolutePathResult.Success successPath1)
                throw new InvalidOperationException("Failed to create path");

            context.Connect(fileSystem, successPath1.Path);
            context.Disconnect();

            // Act
            AbsolutePathResult pathResult2 = AbsolutePath.TryCreate(basePath2);
            if (pathResult2 is not AbsolutePathResult.Success successPath2)
                throw new InvalidOperationException("Failed to create path");

            context.Connect(fileSystem, successPath2.Path);

            // Assert
            Assert.NotNull(context.FileSystem);
            Assert.NotNull(context.ConnectionRoot);
            Assert.Equal(Path.GetFullPath(basePath2).Replace('\\', '/'), context.ConnectionRoot.Value);
        }
        finally
        {
            Directory.Delete(basePath1, true);
            Directory.Delete(basePath2, true);
        }
    }

    [Fact]
    public void IsConnected_WhenNotConnected_ShouldReturnFalse()
    {
        // Arrange
        var output = new MockOutput();
        var input = new MockInput();
        var context = new SessionContext(input, output);

        // Assert
        Assert.False(context.IsConnected);
    }

    private string CreateTempDirectory()
    {
        string tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempPath);
        return tempPath;
    }
}
