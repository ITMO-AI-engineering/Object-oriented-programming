using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public interface IMonsterFactory
{
    IMonster Create(Attack attack, Health health);
}