using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public interface ISpell
{
    IMonster Apply(IMonster monster);
}
