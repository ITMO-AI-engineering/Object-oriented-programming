using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;

namespace Itmo.ObjectOrientedProgramming.Lab3.Board;

public class PlayerBoard
{
    private const int MaxMonsters = 7;
    private readonly List<IMonster> _monsters;
    private int _nextAttackerIndex = 0;
    private int _nextDefenderIndex = 0;

    public PlayerBoard(IEnumerable<IMonster>? initialMonsters = null)
    {
        _monsters = initialMonsters?.Select(m => m.Clone()).ToList() ?? new List<IMonster>();
        if (_monsters.Count > MaxMonsters)
            throw new InvalidOperationException($"Too many monsters");
    }

    public void Add(IMonster monster)
    {
        if (_monsters.Count >= MaxMonsters)
            throw new InvalidOperationException($"Too many monsters");

        _monsters.Add(monster.Clone());
    }

    public bool HasAliveEntities => _monsters.Any(m => m.IsAlive);

    public PlayerBoard CloneForBattle()
    {
        var clonedMonsters = _monsters.Select(m => m.Clone()).ToList();
        return new PlayerBoard(clonedMonsters);
    }

    public IMonster? GetNextAttacker()
    {
        if (!HasAliveEntities)
            return null;

        var alive = _monsters.Where(m => m.IsAlive && m.Attack > 0).ToList();
        if (alive.Count == 0)
            return null;

        if (_nextAttackerIndex >= alive.Count)
            _nextAttackerIndex = 0;

        IMonster attacker = alive[_nextAttackerIndex];
        _nextAttackerIndex++;
        return attacker;
    }

    public IMonster? GetNextDefender()
    {
        var alive = _monsters.Where(m => m.IsAlive).ToList();
        if (alive.Count == 0)
            return null;

        if (_nextDefenderIndex >= alive.Count)
            _nextDefenderIndex = 0;

        IMonster defender = alive[_nextDefenderIndex];
        _nextDefenderIndex++;
        return defender;
    }

    public void ApplySpellToMonster(IMonster monster, ISpell spell)
    {
        int index = _monsters.IndexOf(monster);
        if (index == -1)
            throw new ArgumentException("Monster not found", nameof(monster));

        IMonster monsterAt = _monsters[index];
        _monsters[index] = spell.Apply(monsterAt);
    }

    public IReadOnlyList<IMonster> Entities => _monsters.AsReadOnly();
}