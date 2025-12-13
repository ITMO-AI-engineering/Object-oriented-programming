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
        var context = new SessionContext { Output = output };
        var fileSystem = new LocalFileSystem();

        try
        {
            // Act
            (bool _, AbsolutePath root, string _) = AbsolutePath.TryCreate(basePath);
            if (root is null) throw new InvalidOperationException("Failed to create path");
            context.Connect(fileSystem, root);

            // Assert
            Assert.NotNull(context.FileSystem);
            Assert.NotNull(context.Root);
            Assert.Equal(Path.GetFullPath(basePath).Replace('\\', '/'), context.Root.Value);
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
        var context = new SessionContext { Output = output };
        var fileSystem = new LocalFileSystem();

        try
        {
            (bool _, AbsolutePath root, string _) = AbsolutePath.TryCreate(basePath);
            if (root is null) throw new InvalidOperationException("Failed to create path");
            context.Connect(fileSystem, root);

            // Act
            context.Disconnect();

            // Assert
            Assert.Null(context.FileSystem);
            Assert.Null(context.Root);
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
        var context = new SessionContext { Output = output };
        var fileSystem = new LocalFileSystem();

        try
        {
            (bool _, AbsolutePath root1, string _) = AbsolutePath.TryCreate(basePath1);
            if (root1 is null) throw new InvalidOperationException("Failed to create path");
            context.Connect(fileSystem, root1);
            context.Disconnect();

            // Act
            (bool _, AbsolutePath root2, string _) = AbsolutePath.TryCreate(basePath2);
            if (root2 is null) throw new InvalidOperationException("Failed to create path");
            context.Connect(fileSystem, root2);

            // Assert
            Assert.NotNull(context.FileSystem);
            Assert.NotNull(context.Root);
            Assert.Equal(Path.GetFullPath(basePath2).Replace('\\', '/'), context.Root.Value);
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
        var context = new SessionContext { Output = output };

        // Assert
        Assert.Null(context.FileSystem);
    }

    private string CreateTempDirectory()
    {
        string tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempPath);
        return tempPath;
    }
}
