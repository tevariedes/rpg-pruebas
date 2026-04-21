using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Domain;

namespace Infrastructure
{
    public class BattleUI : MonoBehaviour
    {
        [Header("Player")]
        public TextMeshProUGUI playerNameText;
        public TextMeshProUGUI playerHPText;
        public Slider playerHPBar;

        [Header("Enemy")]
        public TextMeshProUGUI enemyNameText;
        public TextMeshProUGUI enemyHPText;
        public Slider enemyHPBar;

        [Header("Buttons")]
        public Button attackButton;
        public Button defendButton;

        [Header("Log")]
        public TextMeshProUGUI battleLogText;

        public void UpdateCharacterUI(Character player, Character enemy)
        {
            playerNameText.text = player.Name;
            playerHPText.text = $"{player.CurrentHP} / {player.MaxHP}";
            playerHPBar.value = (float)player.CurrentHP / player.MaxHP;

            enemyNameText.text = enemy.Name;
            enemyHPText.text = $"{enemy.CurrentHP} / {enemy.MaxHP}";
            enemyHPBar.value = (float)enemy.CurrentHP / enemy.MaxHP;
        }

        public void SetButtonsInteractable(bool interactable)
        {
            attackButton.interactable = interactable;
            defendButton.interactable = interactable;
        }

        public void AppendLog(string message)
        {
            battleLogText.text += $"\n{message}";
        }

        public void ClearLog()
        {
            battleLogText.text = string.Empty;
        }

        public void ShowResult(BattleOutcome outcome)
        {
            SetButtonsInteractable(false);
            string msg = outcome == BattleOutcome.PlayerWins ? "¡Victoria!" : "¡Derrota!";
            AppendLog($"\n<b>{msg}</b>");
        }
    }
}
