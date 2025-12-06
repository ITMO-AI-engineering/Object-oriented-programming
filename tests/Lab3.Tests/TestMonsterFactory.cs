using Itmo.ObjectOrientedProgramming.Lab3.Catalog;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestMonsterFactory : IMonsterFactory
{
    public IMonster Create(Attack attack, Health health)
    {
        return new TestMonster(attack, health);
    }
}
