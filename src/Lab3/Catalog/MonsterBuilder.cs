using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class MonsterBuilder
{
    private readonly List<IModifierApplier> _modifierAppliers = new();
    private readonly IMonsterFactory _factory;
    private Attack? _attack;
    private Health? _health;

    public MonsterBuilder(IMonsterFactory factory)
    {
        _factory = factory;
    }

    public MonsterBuilder()
    {
        throw new NotImplementedException();
    }

    public MonsterBuilder WithAttack(Attack attack)
    {
        _attack = attack;
        return this;
    }

    public MonsterBuilder WithHealth(Health health)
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
        Attack attack = _attack ?? new Attack(1);
        Health health = _health ?? new Health(1);

        IMonster result = _factory.Create(attack, health);

        foreach (IModifierApplier applier in _modifierAppliers)
            result = applier.ApplyModifier(result);

        return result;
    }
}
