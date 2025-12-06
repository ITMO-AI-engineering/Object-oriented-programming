using Itmo.ObjectOrientedProgramming.Lab3.Battle;
using Itmo.ObjectOrientedProgramming.Lab3.Board;
using Itmo.ObjectOrientedProgramming.Lab3.States;
using Xunit;
using BattleSimulator = Itmo.ObjectOrientedProgramming.Lab3.Battle.Battle;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestBattle
{
    [Fact]
    public void Battle_Player1ShouldWin_WhenPlayer2HasNoMonsters()
    {
        // Arrange
        var board1 = new PlayerBoard([]);
        var board2 = new PlayerBoard([]);
        board1.Add(new TestMonster(new Attack(1), new Health(1)));

        var battle = new BattleSimulator(board1, board2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.Equal(new BattleResult.Player1Wins(), result);
    }

    [Fact]
    public void Battle_Player2ShouldWin_WhenPlayer1HasNoMonsters()
    {
        // Arrange
        var board1 = new PlayerBoard([]);
        var board2 = new PlayerBoard([]);
        board2.Add(new TestMonster(new Attack(1), new Health(1)));

        var battle = new BattleSimulator(board1, board2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.Equal(new BattleResult.Player2Wins(), result);
    }

    [Fact]
    public void Battle_ShouldEndWithPlayer1Win_WhenPlayer1HasStrongerMonsters()
    {
        // Arrange
        var board1 = new PlayerBoard([]);
        var board2 = new PlayerBoard([]);
        board1.Add(new TestMonster(new Attack(5), new Health(5)));
        board2.Add(new TestMonster(new Attack(1), new Health(1)));

        var battle = new BattleSimulator(board1, board2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.Equal(new BattleResult.Player1Wins(), result);
    }

    [Fact]
    public void Battle_ShouldNotModifyOriginalMonsters()
    {
        // Arrange
        var board1 = new PlayerBoard([]);
        var board2 = new PlayerBoard([]);
        var monster1 = new TestMonster(new Attack(3), new Health(2));
        var monster2 = new TestMonster(new Attack(2), new Health(1));
        board1.Add(monster1);
        board2.Add(monster2);

        var battle = new BattleSimulator(board1, board2);

        // Act
        battle.Fight();

        // Assert
        Assert.Equal(3, monster1.Attack.Value);
        Assert.Equal(2, monster1.Health.Value);
        Assert.Equal(2, monster2.Attack.Value);
        Assert.Equal(1, monster2.Health.Value);
    }

    [Fact]
    public void Battle_ShouldHandleDraw_WhenBothPlayersHaveNoAttackers()
    {
        // Arrange
        var board1 = new PlayerBoard([]);
        var board2 = new PlayerBoard([]);
        board1.Add(new TestMonster(new Attack(0), new Health(1)));
        board2.Add(new TestMonster(new Attack(0), new Health(1)));

        var battle = new BattleSimulator(board1, board2);

        // Act
        BattleResult result = battle.Fight();

        // Assert
        Assert.IsType<BattleResult.Draw>(result);
    }
}