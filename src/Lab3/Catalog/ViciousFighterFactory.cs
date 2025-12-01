using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Monster;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class ViciousFighterFactory : IMonsterFactory
{
    public IMonster CreateMonster()
    {
        return new ViciousFighter();
    }
}
