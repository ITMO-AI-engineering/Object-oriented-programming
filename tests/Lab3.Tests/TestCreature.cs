using Itmo.ObjectOrientedProgramming.Lab3.States;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestCreature
{
    [Fact]
    public void Creature_ShouldCreateWithValidParameters()
    {
        // Arrange & Act
        var creature = new TestMonster(new Attack(5), new Health(10));

        // Assert
        Assert.Equal(5, creature.Attack.Value);
        Assert.Equal(10, creature.Health.Value);
        Assert.True(creature.IsAlive);
        Assert.True(creature.CanAttack);
    }

    [Fact]
    public void Creature_ShouldTakeDamage()
    {
        // Arrange
        var creature = new TestMonster(new Attack(5), new Health(10));

        // Act
        creature.TakeDamage(3);

        // Assert
        Assert.Equal(7, creature.Health.Value);
        Assert.True(creature.IsAlive);
    }

    [Fact]
    public void Creature_ShouldDie_WhenDamageExceedsHealth()
    {
        // Arrange
        var creature = new TestMonster(new Attack(5), new Health(10));

        // Act
        creature.TakeDamage(15);

        // Assert
        Assert.Equal(0, creature.Health.Value);
        Assert.False(creature.IsAlive);
        Assert.False(creature.CanAttack);
    }

    [Fact]
    public void Creature_ShouldAttackOtherCreature()
    {
        // Arrange
        var attacker = new TestMonster(new Attack(5), new Health(10));
        var target = new TestMonster(new Attack(3), new Health(8));

        // Act
        attacker.AttackMonster(target);

        // Assert
        Assert.Equal(3, target.Health.Value);
        Assert.Equal(10, attacker.Health.Value);
    }

    [Fact]
    public void Creature_ShouldModifyAttack()
    {
        // Arrange
        var creature = new TestMonster(new Attack(5), new Health(10));

        // Act
        creature.ModifyAttack(3);

        // Assert
        Assert.Equal(8, creature.Attack.Value);
    }

    [Fact]
    public void Creature_ShouldModifyHealth()
    {
        // Arrange
        var creature = new TestMonster(new Attack(5), new Health(10));

        // Act
        creature.ModifyHealth(5);

        // Assert
        Assert.Equal(15, creature.Health.Value);
    }

    [Fact]
    public void Creature_ShouldNotHaveNegativeAttack()
    {
        // Arrange
        var creature = new TestMonster(new Attack(5), new Health(10));

        // Act
        creature.ModifyAttack(-10);

        // Assert
        Assert.Equal(0, creature.Attack.Value);
    }

    [Fact]
    public void Creature_ShouldClone()
    {
        // Arrange
        var creature = new TestMonster(new Attack(5), new Health(10));

        // Act
        Interfaces.IMonster cloned = creature.Clone();

        // Assert
        Assert.Equal(creature.Attack.Value, cloned.Attack.Value);
        Assert.Equal(creature.Health.Value, cloned.Health.Value);
        Assert.NotSame(creature, cloned);
    }
}
