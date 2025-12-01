using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class ProtectionAmulet : ISpell
{
    private static readonly MagicShieldApplier ShieldApplier = new();

    public IMonster Apply(IMonster monster)
    {
        IMonster clone = monster.Clone();
        return ShieldApplier.ApplyModifier(clone);
    }
}
