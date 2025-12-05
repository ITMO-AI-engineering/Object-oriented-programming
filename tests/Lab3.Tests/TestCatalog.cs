using Itmo.ObjectOrientedProgramming.Lab3.Catalog;
using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.Monsters;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestCatalog
{
    [Fact]
    public void MonsterBuilder_ShouldBuildMonsterWithModifiers()
    {
        // Arrange
        var builder = new MonsterBuilder();
        var baseMonster = new Monster(5, 10);

        // Act
        Interfaces.IMonster monster = builder
            .WithFactory(() => baseMonster)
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
        var builder = new MonsterBuilder();
        var baseMonster = new Monster(5, 10);

        // Act
        Interfaces.IMonster monster = builder
            .WithFactory(() => baseMonster)
            .Build();

        // Assert
        Assert.NotNull(monster);
        Assert.Equal(5, monster.Attack);
        Assert.Equal(10, monster.Health);
    }
}