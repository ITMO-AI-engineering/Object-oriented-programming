using Itmo.ObjectOrientedProgramming.Lab3.Monsters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class ImmortalHorrorBuilderFactory : IMonsterBuilderFactory
{
    public MonsterBuilder CreateBuilder()
    {
        return new MonsterBuilder((attack, health) => new ImmortalHorror(attack, health))
            .WithAttack(4)
            .WithHealth(4);
    }
}