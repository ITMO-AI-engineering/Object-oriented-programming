using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.States;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestModifiers
{
    [Fact]
    public void MagicShield_ShouldBlockFirstDamage()
    {
        // Arrange
        var baseMonster = new TestMonster(new Attack(5), new Health(10));
        var applier = new MagicShieldApplier();
        Interfaces.IMonster monsterWithShield = applier.ApplyModifier(baseMonster);

        // Act
        monsterWithShield.TakeDamage(100);

        // Assert
        Assert.Equal(10, monsterWithShield.Health.Value);
        Assert.True(monsterWithShield.IsAlive);
    }

    [Fact]
    public void MagicShield_ShouldNotBlockSecondDamage()
    {
        // Arrange
        var baseMonster = new TestMonster(new Attack(5), new Health(10));
        var applier = new MagicShieldApplier();
        Interfaces.IMonster monsterWithShield = applier.ApplyModifier(baseMonster);

        // Act
        monsterWithShield.TakeDamage(100);
        monsterWithShield.TakeDamage(5);

        // Assert
        Assert.Equal(5, monsterWithShield.Health.Value);
    }

    [Fact]
    public void AttackMastery_ShouldAttackTwice()
    {
        // Arrange
        var baseMonster = new TestMonster(new Attack(5), new Health(10));
        var applier = new AttackMasteryApplier();
        Interfaces.IMonster monsterWithMastery = applier.ApplyModifier(baseMonster);
        var target = new TestMonster(new Attack(3), new Health(20));

        // Act
        monsterWithMastery.AttackMonster(target);

        // Assert
        Assert.Equal(10, target.Health.Value);
    }

    [Fact]
    public void AttackMastery_ShouldNotAttackTwice_IfMonsterDies()
    {
        // Arrange
        var baseMonster = new TestMonster(new Attack(5), new Health(2));
        var applier = new AttackMasteryApplier();
        Interfaces.IMonster monsterWithMastery = applier.ApplyModifier(baseMonster);
        var target = new TestMonster(new Attack(10), new Health(20));

        // Act
        target.AttackMonster(monsterWithMastery);
        monsterWithMastery.AttackMonster(target);

        // Assert
        Assert.False(monsterWithMastery.IsAlive);
        Assert.Equal(20, target.Health.Value);
    }

    [Fact]
    public void MultipleModifiers_ShouldWorkTogether()
    {
        // Arrange
        var baseMonster = new TestMonster(new Attack(5), new Health(10));
        var shieldApplier = new MagicShieldApplier();
        var masteryApplier = new AttackMasteryApplier();
        Interfaces.IMonster monster = masteryApplier.ApplyModifier(shieldApplier.ApplyModifier(baseMonster));

        // Act
        monster.TakeDamage(100);
        var target = new TestMonster(new Attack(3), new Health(20));
        monster.AttackMonster(target);

        // Assert
        Assert.Equal(10, monster.Health.Value);
        Assert.Equal(10, target.Health.Value);
    }
}