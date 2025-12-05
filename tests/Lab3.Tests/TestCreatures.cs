using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.Monsters;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestCreatures
{
    [Fact]
    public void BattleAnalyst_ShouldBoostAttackBeforeFirstAttack()
    {
        // Arrange
        var analyst = new BattleAnalyst();
        var target = new Monster(3, 10);

        // Act
        analyst.AttackMonster(target);

        // Assert
        Assert.Equal(3, analyst.Attack);
        Assert.Equal(7, target.Health);
    }

    [Fact]
    public void BattleAnalyst_ShouldNotBoostAgain_AfterFirstAttack()
    {
        // Arrange
        var analyst = new BattleAnalyst();
        var target1 = new Monster(3, 10);
        var target2 = new Monster(3, 10);

        // Act
        analyst.AttackMonster(target1);
        int attackAfterFirst = analyst.Attack;
        analyst.AttackMonster(target2);

        // Assert
        Assert.Equal(3, analyst.Attack);
        Assert.Equal(attackAfterFirst, analyst.Attack);
    }

    [Fact]
    public void ViciousFighter_ShouldDoubleAttack_WhenTakesNonLethalDamage()
    {
        // Arrange
        var fighter = new ViciousFighter();
        fighter.ModifyHealth(5);
        var attacker = new Monster(2, 10);

        // Act
        attacker.AttackMonster(fighter);

        // Assert
        Assert.Equal(2, fighter.Attack);
        Assert.Equal(4, fighter.Health);
    }

    [Fact]
    public void ViciousFighter_ShouldNotDoubleAttack_WhenTakesLethalDamage()
    {
        // Arrange
        var fighter = new ViciousFighter();
        var attacker = new Monster(10, 10);

        // Act
        attacker.AttackMonster(fighter);

        // Assert
        Assert.Equal(1, fighter.Attack);
        Assert.False(fighter.IsAlive);
    }

    [Fact]
    public void MimicChest_ShouldCopyMaxStats_WhenAttacking()
    {
        // Arrange
        var mimic = new MimicChest();
        var target = new Monster(5, 2);

        // Act
        mimic.AttackMonster(target);

        // Assert
        Assert.Equal(5, mimic.Attack);
        Assert.Equal(2, mimic.Health);
        Assert.Equal(0, target.Health);
    }

    [Fact]
    public void MimicChest_ShouldKeepOwnStats_IfTheyAreHigher()
    {
        // Arrange
        var mimic = new MimicChest();
        mimic.ModifyAttack(9);
        mimic.ModifyHealth(9);
        var target = new Monster(5, 2);

        // Act
        mimic.AttackMonster(target);

        // Assert
        Assert.Equal(10, mimic.Attack);
        Assert.Equal(10, mimic.Health);
    }

    [Fact]
    public void ImmortalHorror_ShouldRevive_WhenTakesLethalDamage()
    {
        // Arrange
        var horror = new ImmortalHorror();
        var attacker = new Monster(10, 10);

        // Act
        attacker.AttackMonster(horror);

        // Assert
        Assert.True(horror.IsAlive);
        Assert.Equal(1, horror.Health);
        Assert.Equal(1, horror.Attack);
    }

    [Fact]
    public void ImmortalHorror_ShouldNotRevive_SecondTime()
    {
        // Arrange
        var horror = new ImmortalHorror();
        var attacker = new Monster(10, 10);

        // Act
        attacker.AttackMonster(horror);
        attacker.AttackMonster(horror);

        // Assert
        Assert.False(horror.IsAlive);
        Assert.Equal(0, horror.Health);
    }

    [Fact]
    public void AmuletMaster_ShouldHaveModifiers()
    {
        // Arrange
        var factory = new Catalog.AmuletMasterFactory();

        // Act
        Interfaces.IMonster monster = factory.CreateMonster();

        // Assert
        Assert.NotNull(monster);
        Assert.IsType<AttackMasteryMonster>(monster);
    }
}

