using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class MonsterBuilder
{
    private readonly List<IModifierApplier> _modifierAppliers = new();
    private readonly System.Func<int, int, IMonster> _factory;
    private int? _attack;
    private int? _health;

    public MonsterBuilder(System.Func<int, int, IMonster> factory)
    {
        _factory = factory;
    }

    public MonsterBuilder WithAttack(int attack)
    {
        _attack = attack;
        return this;
    }

    public MonsterBuilder WithHealth(int health)
    {
        _health = health;
        return this;
    }

    public MonsterBuilder WithModifier(IModifierApplier modifierApplier)
    {
        _modifierAppliers.Add(modifierApplier);
        return this;
    }

    public IMonster Build()
    {
        int attackValue = _attack ?? 1;
        int healthValue = _health ?? 1;
        IMonster result = _factory(attackValue, healthValue);

        foreach (IModifierApplier applier in _modifierAppliers)
        {
            result = applier.ApplyModifier(result);
        }

        return result;
    }
}
