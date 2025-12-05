using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class MonsterBuilder
{
    private readonly List<IModifierApplier> _modifierAppliers = new();
    private Func<IMonster>? _factory;
    private int? _attack;
    private int? _health;

    public MonsterBuilder WithFactory(Func<IMonster> factory)
    {
        _factory = factory;
        return this;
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
        if (_factory == null)
            throw new InvalidOperationException("Factory must be set before building");
        IMonster result = _factory();

        if (_attack.HasValue)
        {
            int currentAttack = result.Attack.Value;
            result.ModifyAttack(-currentAttack + _attack.Value);
        }

        if (_health.HasValue)
        {
            int currentHealth = result.Health.Value;
            result.ModifyHealth(-currentHealth + _health.Value);
        }

        foreach (IModifierApplier applier in _modifierAppliers)
        {
            result = applier.ApplyModifier(result);
        }

        return result;
    }
}
