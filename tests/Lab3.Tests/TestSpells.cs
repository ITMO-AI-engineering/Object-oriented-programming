using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.Monsters;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestSpells
{
    [Fact]
    public void StrengthPotion_ShouldIncreaseAttack()
    {
        // Arrange
        var monster = new Monster(5, 10);
        var spell = new StrengthPotion();

        // Act
        Interfaces.IMonster result = spell.Apply(monster);

        // Assert
        Assert.Equal(10, result.Attack);
        Assert.Equal(5, monster.Attack);
    }

    [Fact]
    public void EndurancePotion_ShouldIncreaseHealth()
    {
        // Arrange
        var monster = new Monster(5, 10);
        var spell = new EndurancePotion();

        // Act
        Interfaces.IMonster result = spell.Apply(monster);

        // Assert
        Assert.Equal(15, result.Health);
        Assert.Equal(10, monster.Health);
    }

    [Fact]
    public void ProtectionAmulet_ShouldAddMagicShield()
    {
        // Arrange
        var monster = new Monster(5, 10);
        var spell = new ProtectionAmulet();

        // Act
        Interfaces.IMonster result = spell.Apply(monster);

        // Assert
        Assert.IsType<MagicShieldMonster>(result);
        result.TakeDamage(100);
        Assert.Equal(10, result.Health);
    }

    [Fact]
    public void MagicMirror_ShouldSwapAttackAndHealth()
    {
        // Arrange
        var monster = new Monster(5, 10);
        var spell = new MagicMirror();

        // Act
        Interfaces.IMonster result = spell.Apply(monster);

        // Assert
        Assert.Equal(10, result.Attack);
        Assert.Equal(5, result.Health);
        Assert.Equal(5, monster.Attack);
        Assert.Equal(10, monster.Health);
    }
}

