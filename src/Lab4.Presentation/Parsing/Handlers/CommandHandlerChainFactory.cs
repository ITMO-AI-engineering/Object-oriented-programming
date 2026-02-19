using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Factories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Local;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Flags;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;

public static class CommandHandlerChainFactory
{
    public static ICommandHandler Create()
    {
        IFileSystemFactoryProvider provider =
            new FileSystemFactoryProvider(
            [
                new LocalFileSystemFactory()
            ]);

        var connect = new ConnectCommandHandler(
            provider,
            new IFlagHandler<ConnectCommandBuilder>[]
            {
                new ConnectModeFlagHandler(),
            },
            new IPositionalParameterHandler<ConnectCommandBuilder>[]
            {
                new ConnectAddressHandler(),
            });

        var disconnect = new DisconnectCommandHandler();

        var treeGoto = new TreeGotoCommandHandler(
        [
            new TreeGotoPathHandler()
        ]);

        var treeList = new TreeListCommandHandler(
        [
            new DepthFlagHandler()
        ]);

        treeGoto.SetNext(treeList);
        var treeCommand = new TreeCommandHandler(treeGoto);

        var fileShow = new FileShowCommandHandler(
            [
                new FileShowModeFlagHandler()
            ],
            new IPositionalParameterHandler<FileShowCommandBuilder>[]
            {
                new FileShowPathHandler(),
            });

        var fileCopy = new FileCopyCommandHandler(
        [
            new FileCopySourceHandler(),
                new FileCopyDestinationHandler()
        ]);

        var fileMove = new FileMoveCommandHandler(
        [
            new FileMoveSourceHandler(),
                new FileMoveDestinationHandler()
        ]);

        var fileDelete = new FileDeleteCommandHandler(
        [
            new FileDeletePathHandler()
        ]);

        var fileRename = new FileRenameCommandHandler(
        [
            new FileRenamePathHandler(),
                new FileRenameNewNameHandler()
        ]);

        fileShow.SetNext(fileCopy);
        fileCopy.SetNext(fileMove);
        fileMove.SetNext(fileDelete);
        fileDelete.SetNext(fileRename);

        var fileCommand = new FileCommandHandler(fileShow);

        connect.SetNext(disconnect);
        disconnect.SetNext(treeCommand);
        treeCommand.SetNext(fileCommand);

        return connect;
    }
}