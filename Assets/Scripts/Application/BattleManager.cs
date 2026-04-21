using Domain;
using UnityEngine;

namespace Application
{
    public class BattleManager
    {
        public Character Player { get; private set; }
        public Character Enemy { get; private set; }

        public BattleManager(Character player, Character enemy)
        {
            Player = player;
            Enemy = enemy;
        }

        public BattleResult ProcessTurn(BattleAction playerAction)
        {
            Player.ResetTurn();
            Enemy.ResetTurn();

            BattleAction enemyAction = ChooseEnemyAction();

            // Apply defend states before damage
            if (playerAction == BattleAction.Defend)
                Player.SetDefending(true);

            if (enemyAction == BattleAction.Defend)
                Enemy.SetDefending(true);

            // Resolve damage
            int damageToEnemy = 0;
            int damageToPlayer = 0;

            if (playerAction == BattleAction.Attack)
                damageToEnemy = Enemy.TakeDamage(Player.AttackPower);

            if (enemyAction == BattleAction.Attack)
                damageToPlayer = Player.TakeDamage(Enemy.AttackPower);

            // Determine outcome
            BattleOutcome outcome = BattleOutcome.Ongoing;
            if (!Enemy.IsAlive) outcome = BattleOutcome.PlayerWins;
            else if (!Player.IsAlive) outcome = BattleOutcome.EnemyWins;

            return new BattleResult
            {
                PlayerAction = playerAction,
                EnemyAction = enemyAction,
                DamageToEnemy = damageToEnemy,
                DamageToPlayer = damageToPlayer,
                Outcome = outcome
            };
        }

        private BattleAction ChooseEnemyAction()
        {
            // Simple AI: 70% attack, 30% defend
            return Random.value < 0.7f ? BattleAction.Attack : BattleAction.Defend;
        }
    }
}
