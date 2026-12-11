using UnityEngine;
using TMPro;

public class GameHUDController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text enemyHealthText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text phaseText;

    [Header("Timer")]
    private float elapsedTime;

    private void Start()
    {
        elapsedTime = 0f;

        UpdateHealthDisplay();
        UpdateEnemyHealthDisplay();
        UpdateTimerDisplay();
    }

    private void Update()
    {
        if (playerHealth != null && !playerHealth.IsDead)
        {
            elapsedTime += Time.deltaTime;
        }

        UpdateHealthDisplay();
        UpdateEnemyHealthDisplay();
        UpdateTimerDisplay();
    }

    private void UpdateHealthDisplay()
    {
        if (playerHealth == null || healthText == null)
            return;

        healthText.text =
            "VIDA: " + playerHealth.CurrentHealth +
            " / " + playerHealth.MaxHealth;
    }

    private void UpdateEnemyHealthDisplay()
    {
        if (enemyHealth == null || enemyHealthText == null)
            return;

        enemyHealthText.text =
            "ENEMIGO: " + enemyHealth.CurrentHealth +
            " / " + enemyHealth.MaxHealth;
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);

        timerText.text = string.Format(
            "TIEMPO: {0:00}:{1:00}",
            minutes,
            seconds
        );
    }

    public void SetPhaseText(string message)
    {
        if (phaseText != null)
        {
            phaseText.text = message;
        }
    }
}
