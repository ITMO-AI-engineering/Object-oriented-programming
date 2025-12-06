using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.Monsters;
using Itmo.ObjectOrientedProgramming.Lab3.States;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestCreatures
{
    [Fact]
    public void BattleAnalyst_ShouldBoostAttackBeforeFirstAttack()
    {
        // Arrange
        var analyst = new BattleAnalyst(new Attack(1), new Health(1));
        var target = new TestMonster(new Attack(3), new Health(10));

        // Act
        analyst.AttackMonster(target);

        // Assert
        Assert.Equal(3, analyst.Attack.Value);
        Assert.Equal(7, target.Health.Value);
    }

    [Fact]
    public void BattleAnalyst_ShouldNotBoostAgain_AfterFirstAttack()
    {
        // Arrange
        var analyst = new BattleAnalyst(new Attack(1), new Health(1));
        var target1 = new TestMonster(new Attack(3), new Health(10));
        var target2 = new TestMonster(new Attack(3), new Health(10));

        // Act
        analyst.AttackMonster(target1);
        int attackAfterFirst = analyst.Attack.Value;
        analyst.AttackMonster(target2);

        // Assert
        Assert.Equal(3, analyst.Attack.Value);
        Assert.Equal(attackAfterFirst, analyst.Attack.Value);
    }

    [Fact]
    public void ViciousFighter_ShouldDoubleAttack_WhenTakesNonLethalDamage()
    {
        // Arrange
        var fighter = new ViciousFighter(new Attack(1), new Health(1));
        fighter.ModifyHealth(5);
        var attacker = new TestMonster(new Attack(2), new Health(10));

        // Act
        attacker.AttackMonster(fighter);

        // Assert
        Assert.Equal(2, fighter.Attack.Value);
        Assert.Equal(4, fighter.Health.Value);
    }

    [Fact]
    public void ViciousFighter_ShouldNotDoubleAttack_WhenTakesLethalDamage()
    {
        // Arrange
        var fighter = new ViciousFighter(new Attack(1), new Health(1));
        var attacker = new TestMonster(new Attack(10), new Health(10));

        // Act
        attacker.AttackMonster(fighter);

        // Assert
        Assert.Equal(1, fighter.Attack.Value);
        Assert.False(fighter.IsAlive);
    }

    [Fact]
    public void MimicChest_ShouldCopyMaxStats_WhenAttacking()
    {
        // Arrange
        var mimic = new MimicChest(new Attack(1), new Health(1));
        var target = new TestMonster(new Attack(5), new Health(2));

        // Act
        mimic.AttackMonster(target);

        // Assert
        Assert.Equal(5, mimic.Attack.Value);
        Assert.Equal(2, mimic.Health.Value);
        Assert.Equal(0, target.Health.Value);
    }

    [Fact]
    public void MimicChest_ShouldKeepOwnStats_IfTheyAreHigher()
    {
        // Arrange
        var mimic = new MimicChest(new Attack(1), new Health(1));
        mimic.ModifyAttack(9);
        mimic.ModifyHealth(9);
        var target = new TestMonster(new Attack(5), new Health(2));

        // Act
        mimic.AttackMonster(target);

        // Assert
        Assert.Equal(10, mimic.Attack.Value);
        Assert.Equal(10, mimic.Health.Value);
    }

    [Fact]
    public void ImmortalHorror_ShouldRevive_WhenTakesLethalDamage()
    {
        // Arrange
        var horror = new ImmortalHorror(new Attack(1), new Health(1));
        var attacker = new TestMonster(new Attack(10), new Health(10));

        // Act
        attacker.AttackMonster(horror);

        // Assert
        Assert.True(horror.IsAlive);
        Assert.Equal(1, horror.Health.Value);
        Assert.Equal(1, horror.Attack.Value);
    }

    [Fact]
    public void ImmortalHorror_ShouldNotRevive_SecondTime()
    {
        // Arrange
        var horror = new ImmortalHorror(new Attack(1), new Health(1));
        var attacker = new TestMonster(new Attack(10), new Health(10));

        // Act
        attacker.AttackMonster(horror);
        attacker.AttackMonster(horror);

        // Assert
        Assert.False(horror.IsAlive);
        Assert.Equal(0, horror.Health.Value);
    }

    [Fact]
    public void AmuletMaster_ShouldHaveModifiers()
    {
        // Arrange
        var factory = new Catalog.AmuletMasterBuilderFactory();

        // Act
        Interfaces.IMonster monster = factory.CreateBuilder().Build();

        // Assert
        Assert.NotNull(monster);
        Assert.IsType<AttackMasteryMonster>(monster);
    }
}