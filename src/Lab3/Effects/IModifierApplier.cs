using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Effects;

public interface IModifierApplier
{
    IMonster ApplyModifier(IMonster monster);
}
