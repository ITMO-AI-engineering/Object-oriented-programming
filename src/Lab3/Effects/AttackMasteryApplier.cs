using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Effects;

public sealed class AttackMasteryApplier : IModifierApplier
{
    public IMonster ApplyModifier(IMonster monster)
    {
        return new AttackMasteryMonster(monster);
    }
}
