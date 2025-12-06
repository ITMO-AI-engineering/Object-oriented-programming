using Itmo.ObjectOrientedProgramming.Lab3.Board;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.States;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestBoard
{
    [Fact]
    public void PlayerBoard_ShouldAddMonster()
    {
        // Arrange
        var board = new PlayerBoard([]);
        var monster = new TestMonster(new Attack(5), new Health(10));

        // Act
        board.Add(monster);

        // Assert
        Assert.True(board.HasAliveEntities);
    }

    [Fact]
    public void PlayerBoard_ShouldNotExceedMaxMonsters()
    {
        // Arrange
        var board = new PlayerBoard([]);

        // Act
        for (int i = 0; i < 7; i++)
        {
            board.Add(new TestMonster(new Attack(1), new Health(1)));
        }

        // Assert
        Assert.Throws<InvalidOperationException>(() => board.Add(new TestMonster(new Attack(1), new Health(1))));
    }

    [Fact]
    public void PlayerBoard_ShouldGetAttackingMonsters()
    {
        // Arrange
        var board = new PlayerBoard([]);
        board.Add(new TestMonster(new Attack(5), new Health(10)));
        board.Add(new TestMonster(new Attack(0), new Health(1)));
        board.Add(new TestMonster(new Attack(3), new Health(1)));

        IMonster? monsterOnBoard = null;
        for (int i = 0; i < 10; i++)
        {
            IMonster? defender = board.GetNextDefender();
            if (defender != null && defender.Attack.Value == 3)
            {
                monsterOnBoard = defender;
                break;
            }
        }

        Assert.NotNull(monsterOnBoard);
        monsterOnBoard?.TakeDamage(10);

        // Act
        IMonster? attacker = board.GetNextAttacker();

        // Assert
        Assert.NotNull(attacker);
        Assert.Equal(5, attacker?.Attack.Value);
    }

    [Fact]
    public void PlayerBoard_ShouldGetAttackableMonsters()
    {
        // Arrange
        var board = new PlayerBoard([]);
        board.Add(new TestMonster(new Attack(5), new Health(10)));
        board.Add(new TestMonster(new Attack(3), new Health(1)));

        IMonster? monsterOnBoard = null;
        for (int i = 0; i < 10; i++)
        {
            IMonster? tempDefender = board.GetNextDefender();
            if (tempDefender != null && tempDefender.Attack.Value == 3)
            {
                monsterOnBoard = tempDefender;
                break;
            }
        }

        Assert.NotNull(monsterOnBoard);
        monsterOnBoard?.TakeDamage(10);

        // Act
        IMonster? defender = board.GetNextDefender();

        // Assert
        Assert.NotNull(defender);
        Assert.True(defender?.IsAlive);
    }

    [Fact]
    public void PlayerBoard_ShouldGetOnlyAliveMonsters()
    {
        // Arrange
        var board = new PlayerBoard([]);
        board.Add(new TestMonster(new Attack(5), new Health(10)));
        board.Add(new TestMonster(new Attack(3), new Health(1)));

        // Act
        IMonster? deadMonster = null;
        for (int i = 0; i < 10; i++)
        {
            IMonster? defender = board.GetNextDefender();
            if (defender == null || defender.Attack.Value != 3) continue;
            deadMonster = defender;
            break;
        }

        Assert.NotNull(deadMonster);
        deadMonster?.TakeDamage(10);

        // Assert
        IMonster? defenderAfter = board.GetNextDefender();
        Assert.NotNull(defenderAfter);
        Assert.Equal(5, defenderAfter?.Attack.Value);
    }

    [Fact]
    public void PlayerBoard_ShouldCloneMonsters_WhenAdding()
    {
        // Arrange
        var board = new PlayerBoard([]);
        var monster = new TestMonster(new Attack(5), new Health(10));

        // Act
        board.Add(monster);
        monster.ModifyAttack(10);

        // Assert
        IMonster? boardMonster = board.GetNextDefender();
        Assert.NotNull(boardMonster);
        Assert.Equal(5, boardMonster?.Attack.Value);
        Assert.NotSame(monster, boardMonster);
    }
}