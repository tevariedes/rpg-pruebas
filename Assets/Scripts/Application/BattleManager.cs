using System.Collections.Generic;
using System.Linq;
using Domain;
using UnityEngine;

namespace Application
{
    public class BattleManager
    {
        public Character Player { get; private set; }
        public List<Character> Enemies { get; private set; }

        public IEnumerable<Character> AliveEnemies => Enemies.Where(e => e.IsAlive);

        public BattleManager(Character player, List<Character> enemies)
        {
            Player = player;
            Enemies = enemies;
        }

        public BattleResult ProcessTurn(BattleAction playerAction)
        {
            Player.ResetTurn();
            foreach (var e in AliveEnemies) e.ResetTurn();

            var result = new BattleResult { PlayerAction = playerAction };

            // --- Acción del jugador ---
            if (playerAction == BattleAction.Defend)
            {
                Player.SetDefending(true);
            }
            else if (playerAction == BattleAction.Attack)
            {
                var targets = AliveEnemies.ToList();
                if (targets.Count > 0)
                {
                    var target = targets[Random.Range(0, targets.Count)];
                    int dmg = target.TakeDamage(Player.AttackPower);
                    result.DamageToEnemies[target] = dmg;
                }
            }
            else if (playerAction == BattleAction.AttackAll)
            {
                var targets = AliveEnemies.ToList();
                if (targets.Count > 0)
                {
                    int splitPower = Mathf.Max(1, Player.AttackPower / targets.Count);
                    foreach (var target in targets)
                    {
                        int dmg = target.TakeDamage(splitPower);
                        result.DamageToEnemies[target] = dmg;
                    }
                }
            }

            // --- Acción de cada enemigo vivo ---
            foreach (var enemy in AliveEnemies.ToList())
            {
                var enemyAction = ChooseEnemyAction();
                var enemyResult = new EnemyTurnResult { Enemy = enemy, Action = enemyAction };

                if (enemyAction == BattleAction.Defend)
                    enemy.SetDefending(true);
                else if (enemyAction == BattleAction.Attack)
                    enemyResult.DamageToPlayer = Player.TakeDamage(enemy.AttackPower);

                result.EnemyResults.Add(enemyResult);
            }

            // --- Outcome ---
            if (!AliveEnemies.Any())
                result.Outcome = BattleOutcome.PlayerWins;
            else if (!Player.IsAlive)
                result.Outcome = BattleOutcome.EnemyWins;
            else
                result.Outcome = BattleOutcome.Ongoing;

            return result;
        }

        private BattleAction ChooseEnemyAction()
        {
            return Random.value < 0.7f ? BattleAction.Attack : BattleAction.Defend;
        }
    }
}
