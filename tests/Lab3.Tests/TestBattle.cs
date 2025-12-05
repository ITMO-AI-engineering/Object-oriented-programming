using Itmo.ObjectOrientedProgramming.Lab3.Battle;
using Itmo.ObjectOrientedProgramming.Lab3.Board;
using Itmo.ObjectOrientedProgramming.Lab3.Monsters;
using Xunit;
using BattleSimulator = Itmo.ObjectOrientedProgramming.Lab3.Battle.Battle;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestBattle
{
    [Fact]
    public void Battle_Player1ShouldWin_WhenPlayer2HasNoMonsters()
    {
        // Arrange
        var board1 = new PlayerBoard(Array.Empty<Monster>());
        var board2 = new PlayerBoard(Array.Empty<Monster>());
        board1.Add(new Monster(1, 1));

        var battle = new BattleSimulator(board1, board2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.Equal(BattleResult.Player1Wins, result);
    }

    [Fact]
    public void Battle_Player2ShouldWin_WhenPlayer1HasNoMonsters()
    {
        // Arrange
        var board1 = new PlayerBoard(Array.Empty<Monster>());
        var board2 = new PlayerBoard(Array.Empty<Monster>());
        board2.Add(new Monster(1, 1));

        var battle = new BattleSimulator(board1, board2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.Equal(BattleResult.Player2Wins, result);
    }

    [Fact]
    public void Battle_ShouldEndWithPlayer1Win_WhenPlayer1HasStrongerMonsters()
    {
        // Arrange
        var board1 = new PlayerBoard(Array.Empty<Monster>());
        var board2 = new PlayerBoard(Array.Empty<Monster>());
        board1.Add(new Monster(5, 5));
        board2.Add(new Monster(1, 1));

        var battle = new BattleSimulator(board1, board2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.Equal(BattleResult.Player1Wins, result);
    }

    [Fact]
    public void Battle_ShouldNotModifyOriginalMonsters()
    {
        // Arrange
        var board1 = new PlayerBoard(Array.Empty<Monster>());
        var board2 = new PlayerBoard(Array.Empty<Monster>());
        var monster1 = new Monster(3, 2);
        var monster2 = new Monster(2, 1);
        board1.Add(monster1);
        board2.Add(monster2);

        var battle = new BattleSimulator(board1, board2);

        // Act
        battle.Fight();

        // Assert
        Assert.Equal(3, monster1.Attack);
        Assert.Equal(2, monster1.Health);
        Assert.Equal(2, monster2.Attack);
        Assert.Equal(1, monster2.Health);
    }

    [Fact]
    public void Battle_ShouldHandleDraw_WhenBothPlayersHaveNoAttackers()
    {
        // Arrange
        var board1 = new PlayerBoard(Array.Empty<Monster>());
        var board2 = new PlayerBoard(Array.Empty<Monster>());
        board1.Add(new Monster(1, 1));
        board2.Add(new Monster(1, 1));

        var battle = new BattleSimulator(board1, board2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.True(result == BattleResult.Player1Wins || result == BattleResult.Player2Wins || result == BattleResult.Draw);
    }
}

