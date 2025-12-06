using Itmo.ObjectOrientedProgramming.Lab3.Board;

namespace Itmo.ObjectOrientedProgramming.Lab3.Battle;

public class Battle
{
    private readonly PlayerBoard _player1;
    private readonly PlayerBoard _player2;

    public Battle(PlayerBoard player1, PlayerBoard player2)
    {
        _player1 = player1.CloneForBattle();
        _player2 = player2.CloneForBattle();
    }

    public BattleResult Fight()
    {
        int turn = 0;
        const int maxTurns = 200;

        while (turn < maxTurns)
        {
            bool player1Turn = turn % 2 == 0;

            PlayerBoard attackerBoard = player1Turn ? _player1 : _player2;
            PlayerBoard defenderBoard = player1Turn ? _player2 : _player1;

            Interfaces.IMonster? attacker = attackerBoard.GetNextAttacker();
            Interfaces.IMonster? defender = defenderBoard.GetNextDefender();

            if (attacker is null && defender is null)
                return new BattleResult.Draw();

            if (attacker is null)
            {
                Interfaces.IMonster? otherAttacker = defenderBoard.GetNextAttacker();
                if (otherAttacker is null)
                    return new BattleResult.Draw();

                turn++;
                continue;
            }

            if (defender is null)
                return player1Turn ? new BattleResult.Player1Wins() : new BattleResult.Player2Wins();

            attacker.AttackMonster(defender);
            turn++;
        }

        return new BattleResult.Draw();
    }
}