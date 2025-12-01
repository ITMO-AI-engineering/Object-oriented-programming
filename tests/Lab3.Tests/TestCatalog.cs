using Itmo.ObjectOrientedProgramming.Lab3.Catalog;
using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.Monster;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestCatalog
{
    [Fact]
    public void MonsterCatalog_ShouldRegisterAndCreateMonster()
    {
        // Arrange
        var catalog = new MonsterCatalog();
        catalog.RegisterFactory("BattleAnalyst", new BattleAnalystFactory());

        // Act
        Interfaces.IMonster monster = catalog.CreateMonster("BattleAnalyst");

        // Assert
        Assert.NotNull(monster);
        Assert.IsType<BattleAnalyst>(monster);
    }

    [Fact]
    public void MonsterCatalog_ShouldThrowException_WhenMonsterNotFound()
    {
        // Arrange
        var catalog = new MonsterCatalog();

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() => catalog.CreateMonster("Unknown"));
    }

    [Fact]
    public void MonsterBuilder_ShouldBuildMonsterWithModifiers()
    {
        // Arrange
        var builder = new MonsterBuilder();
        var baseMonster = new Models.Monster(5, 10);

        // Act
        Interfaces.IMonster monster = builder
            .WithMonster(baseMonster)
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
        var baseMonster = new Models.Monster(5, 10);

        // Act
        Interfaces.IMonster monster = builder
            .WithMonster(baseMonster)
            .Build();

        // Assert
        Assert.NotNull(monster);
        Assert.Equal(5, monster.Attack);
        Assert.Equal(10, monster.Health);
    }
}