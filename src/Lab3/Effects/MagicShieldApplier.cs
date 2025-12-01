using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Effects;

public sealed class MagicShieldApplier : IModifierApplier
{
    public IMonster ApplyModifier(IMonster monster)
    {
        return new MagicShieldMonster(monster);
    }
}
