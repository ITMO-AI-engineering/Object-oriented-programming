using Itmo.ObjectOrientedProgramming.Lab3.Catalog;
using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.States;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestCatalog
{
    [Fact]
    public void MonsterBuilder_ShouldBuildMonsterWithModifiers()
    {
        // Arrange
        MonsterBuilder builder = new MonsterBuilder(new TestMonsterFactory())
            .WithAttack(new Attack(5))
            .WithHealth(new Health(10));

        // Act
        Interfaces.IMonster monster = builder
            .WithModifier(new MagicShieldApplier())
            .Build();

        // Assert
        Assert.NotNull(monster);
        Assert.IsType<MagicShieldMonster>(monster);
    }

    [Fact]
    public void MonsterBuilder_ShouldBuildMonsterWithMonster()
    {
        // Arrange
        MonsterBuilder builder = new MonsterBuilder(new TestMonsterFactory())
            .WithAttack(new Attack(5))
            .WithHealth(new Health(10));

        // Act
        Interfaces.IMonster monster = builder.Build();

        // Assert
        Assert.NotNull(monster);
        Assert.Equal(5, monster.Attack.Value);
        Assert.Equal(10, monster.Health.Value);
    }
}