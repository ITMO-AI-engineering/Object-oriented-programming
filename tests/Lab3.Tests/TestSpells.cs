using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.States;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestSpells
{
    [Fact]
    public void StrengthPotion_ShouldIncreaseAttack()
    {
        // Arrange
        var monster = new TestMonster(new Attack(5), new Health(10));
        var spell = new StrengthPotion();

        // Act
        Interfaces.IMonster result = spell.Apply(monster);

        // Assert
        Assert.Equal(10, result.Attack.Value);
        Assert.Equal(5, monster.Attack.Value);
    }

    [Fact]
    public void EndurancePotion_ShouldIncreaseHealth()
    {
        // Arrange
        var monster = new TestMonster(new Attack(5), new Health(10));
        var spell = new EndurancePotion();

        // Act
        Interfaces.IMonster result = spell.Apply(monster);

        // Assert
        Assert.Equal(15, result.Health.Value);
        Assert.Equal(10, monster.Health.Value);
    }

    [Fact]
    public void ProtectionAmulet_ShouldAddMagicShield()
    {
        // Arrange
        var monster = new TestMonster(new Attack(5), new Health(10));
        var spell = new ProtectionAmulet();

        // Act
        Interfaces.IMonster result = spell.Apply(monster);

        // Assert
        Assert.IsType<MagicShieldMonster>(result);
        result.TakeDamage(100);
        Assert.Equal(10, result.Health.Value);
    }

    [Fact]
    public void MagicMirror_ShouldSwapAttackAndHealth()
    {
        // Arrange
        var monster = new TestMonster(new Attack(5), new Health(10));
        var spell = new MagicMirror();

        // Act
        Interfaces.IMonster result = spell.Apply(monster);

        // Assert
        Assert.Equal(10, result.Attack.Value);
        Assert.Equal(5, result.Health.Value);
        Assert.Equal(5, monster.Attack.Value);
        Assert.Equal(10, monster.Health.Value);
    }
}