using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class MonsterBuilder
{
    private readonly List<IModifierApplier> _modifierAppliers = new();
    private IMonster? _baseMonster;

    public MonsterBuilder WithMonster(IMonster monster)
    {
        _baseMonster = monster;
        return this;
    }

    public MonsterBuilder WithModifier(IModifierApplier modifierApplier)
    {
        _modifierAppliers.Add(modifierApplier);
        return this;
    }

    public IMonster Build()
    {
        if (_baseMonster is null)
            throw new InvalidOperationException("Base monster must be set before building");

        IMonster baseMonster = _baseMonster;
        IMonster result = baseMonster.Clone();

        foreach (IModifierApplier applier in _modifierAppliers)
        {
            result = applier.ApplyModifier(result);
        }

        return result;
    }
}
