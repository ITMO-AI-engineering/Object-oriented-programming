using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class MonsterCatalog
{
    private readonly Dictionary<string, IMonsterFactory> _factories;

    public MonsterCatalog()
    {
        _factories = new Dictionary<string, IMonsterFactory>();
    }

    public void RegisterFactory(string name, IMonsterFactory factory)
    {
        _factories[name] = factory;
    }

    public IMonster CreateMonster(string name)
    {
        if (!_factories.TryGetValue(name, out IMonsterFactory? factory))
            throw new KeyNotFoundException($"Monster '{name}' not found in catalog");

        return factory.CreateMonster();
    }
}
