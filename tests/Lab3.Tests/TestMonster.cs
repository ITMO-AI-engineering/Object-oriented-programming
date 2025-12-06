using Itmo.ObjectOrientedProgramming.Lab3.Monsters;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class TestMonster : Monster
{
    public TestMonster(Attack attack, Health health) : base(attack, health)
    {
    }

    public override Interfaces.IMonster Clone()
    {
        return new TestMonster(Attack.Value, Health.Value);
    }
}

