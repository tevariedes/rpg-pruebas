using UnityEngine;
using Domain;
using Application;

namespace Infrastructure
{
    public class BattleController : MonoBehaviour
    {
        [Header("Config")]
        public string playerName = "Héroe";
        public int playerMaxHP = 100;
        public int playerAttack = 20;
        public int playerDefense = 5;

        public string enemyName = "Goblin";
        public int enemyMaxHP = 80;
        public int enemyAttack = 15;
        public int enemyDefense = 3;

        [Header("References")]
        public BattleUI battleUI;

        private BattleManager _battleManager;

        private void Start()
        {
            var player = new Character(playerName, playerMaxHP, playerAttack, playerDefense);
            var enemy = new Character(enemyName, enemyMaxHP, enemyAttack, enemyDefense);
            _battleManager = new BattleManager(player, enemy);

            battleUI.attackButton.onClick.AddListener(() => OnPlayerAction(BattleAction.Attack));
            battleUI.defendButton.onClick.AddListener(() => OnPlayerAction(BattleAction.Defend));

            battleUI.UpdateCharacterUI(player, enemy);
            battleUI.AppendLog("¡La batalla comienza!");
        }

        private void OnPlayerAction(BattleAction action)
        {
            battleUI.SetButtonsInteractable(false);

            BattleResult result = _battleManager.ProcessTurn(action);

            LogResult(result);
            battleUI.UpdateCharacterUI(_battleManager.Player, _battleManager.Enemy);

            if (result.Outcome != BattleOutcome.Ongoing)
            {
                battleUI.ShowResult(result.Outcome);
                return;
            }

            battleUI.SetButtonsInteractable(true);
        }

        private void LogResult(BattleResult result)
        {
            string playerActionText = result.PlayerAction == BattleAction.Attack
                ? $"{_battleManager.Player.Name} ataca → {result.DamageToEnemy} daño al {_battleManager.Enemy.Name}"
                : $"{_battleManager.Player.Name} se defiende";

            string enemyActionText = result.EnemyAction == BattleAction.Attack
                ? $"{_battleManager.Enemy.Name} ataca → {result.DamageToPlayer} daño al {_battleManager.Player.Name}"
                : $"{_battleManager.Enemy.Name} se defiende";

            battleUI.AppendLog("--- Turno ---");
            battleUI.AppendLog(playerActionText);
            battleUI.AppendLog(enemyActionText);
        }
    }
}
