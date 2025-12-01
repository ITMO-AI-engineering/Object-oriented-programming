using Itmo.ObjectOrientedProgramming.Lab3.Board;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestBoard
{
    [Fact]
    public void PlayerBoard_ShouldAddMonster()
    {
        // Arrange
        var board = new PlayerBoard();
        var monster = new Models.Monster(5, 10);

        // Act
        board.Add(monster);

        // Assert
        Assert.True(board.HasAliveEntities);
    }

    [Fact]
    public void PlayerBoard_ShouldNotExceedMaxMonsters()
    {
        // Arrange
        var board = new PlayerBoard();

        // Act
        for (int i = 0; i < 7; i++)
        {
            board.Add(new Models.Monster(1, 1));
        }

        // Assert
        Assert.Throws<InvalidOperationException>(() => board.Add(new Models.Monster(1, 1)));
    }

    [Fact]
    public void PlayerBoard_ShouldGetAttackingMonsters()
    {
        // Arrange
        var board = new PlayerBoard();
        board.Add(new Models.Monster(5, 10));
        board.Add(new Models.Monster(0, 1));
        var monster = new Models.Monster(3, 1);
        board.Add(monster);

        Interfaces.IMonster monsterOnBoard = board.Entities.First(m => m.Attack == 3);
        monsterOnBoard.TakeDamage(10);

        // Act
        Interfaces.IMonster? attacker = board.GetNextAttacker();

        // Assert
        Assert.NotNull(attacker);
        Assert.Equal(5, attacker.Attack);
    }

    [Fact]
    public void PlayerBoard_ShouldGetAttackableMonsters()
    {
        // Arrange
        var board = new PlayerBoard();
        board.Add(new Models.Monster(5, 10));
        var monster = new Models.Monster(3, 1);
        board.Add(monster);

        Interfaces.IMonster monsterOnBoard = board.Entities.First(m => m.Attack == 3);
        monsterOnBoard.TakeDamage(10);

        // Act
        Interfaces.IMonster? defender = board.GetNextDefender();

        // Assert
        Assert.NotNull(defender);
        Assert.True(defender.IsAlive);
    }

    [Fact]
    public void PlayerBoard_ShouldGetOnlyAliveMonsters()
    {
        // Arrange
        var board = new PlayerBoard();
        var alive = new Models.Monster(5, 10);
        var dead = new Models.Monster(3, 1);
        board.Add(alive);
        board.Add(dead);
        Interfaces.IMonster deadMonsterOnBoard = board.Entities.First(m => m.Attack == 3);

        // Act
        deadMonsterOnBoard.TakeDamage(10);

        // Assert
        Interfaces.IMonster? defender = board.GetNextDefender();
        Assert.NotNull(defender);
        Assert.Equal(5, defender.Attack);
    }

    [Fact]
    public void PlayerBoard_ShouldCloneMonsters_WhenAdding()
    {
        // Arrange
        var board = new PlayerBoard();
        var monster = new Models.Monster(5, 10);

        // Act
        board.Add(monster);
        monster.ModifyAttack(10);

        // Assert
        Interfaces.IMonster boardMonster = board.Entities.First();
        Assert.Equal(5, boardMonster.Attack);
        Assert.NotSame(monster, boardMonster);
    }
}

