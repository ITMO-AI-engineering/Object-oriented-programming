using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestCreature
{
    [Fact]
    public void Creature_ShouldCreateWithValidParameters()
    {
        // Arrange & Act
        var creature = new Models.Monster(5, 10);

        // Assert
        Assert.Equal(5, creature.Attack);
        Assert.Equal(10, creature.Health);
        Assert.True(creature.IsAlive);
        Assert.True(creature.CanAttack);
    }

    [Fact]
    public void Creature_ShouldThrowException_WhenAttackIsNegative()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Models.Monster(-1, 10));
    }

    [Fact]
    public void Creature_ShouldThrowException_WhenHealthIsZeroOrNegative()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Models.Monster(5, 0));
        Assert.Throws<ArgumentException>(() => new Models.Monster(5, -1));
    }

    [Fact]
    public void Creature_ShouldTakeDamage()
    {
        // Arrange
        var creature = new Models.Monster(5, 10);

        // Act
        creature.TakeDamage(3);

        // Assert
        Assert.Equal(7, creature.Health);
        Assert.True(creature.IsAlive);
    }

    [Fact]
    public void Creature_ShouldDie_WhenDamageExceedsHealth()
    {
        // Arrange
        var creature = new Models.Monster(5, 10);

        // Act
        creature.TakeDamage(15);

        // Assert
        Assert.Equal(0, creature.Health);
        Assert.False(creature.IsAlive);
        Assert.False(creature.CanAttack);
    }

    [Fact]
    public void Creature_ShouldAttackOtherCreature()
    {
        // Arrange
        var attacker = new Models.Monster(5, 10);
        var target = new Models.Monster(3, 8);

        // Act
        attacker.AttackMonster(target);

        // Assert
        Assert.Equal(3, target.Health);
        Assert.Equal(10, attacker.Health);
    }

    [Fact]
    public void Creature_ShouldModifyAttack()
    {
        // Arrange
        var creature = new Models.Monster(5, 10);

        // Act
        creature.ModifyAttack(3);

        // Assert
        Assert.Equal(8, creature.Attack);
    }

    [Fact]
    public void Creature_ShouldModifyHealth()
    {
        // Arrange
        var creature = new Models.Monster(5, 10);

        // Act
        creature.ModifyHealth(5);

        // Assert
        Assert.Equal(15, creature.Health);
    }

    [Fact]
    public void Creature_ShouldNotHaveNegativeAttack()
    {
        // Arrange
        var creature = new Models.Monster(5, 10);

        // Act
        creature.ModifyAttack(-10);

        // Assert
        Assert.Equal(0, creature.Attack);
    }

    [Fact]
    public void Creature_ShouldClone()
    {
        // Arrange
        var creature = new Models.Monster(5, 10);

        // Act
        Interfaces.IMonster cloned = creature.Clone();

        // Assert
        Assert.Equal(creature.Attack, cloned.Attack);
        Assert.Equal(creature.Health, cloned.Health);
        Assert.NotSame(creature, cloned);
    }
}

