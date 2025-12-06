using Itmo.ObjectOrientedProgramming.Lab3.Monsters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class MimicChestBuilderFactory : IMonsterBuilderFactory
{
    public MonsterBuilder CreateBuilder()
    {
        return new MonsterBuilder((attack, health) => new MimicChest(attack, health))
            .WithAttack(1)
            .WithHealth(1);
    }
}