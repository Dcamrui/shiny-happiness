using UnityEngine;

public class GameManager : MonoBehaviour
{
    private enum GamePhase
    {
        Survival,
        Attack,
        GameOver,
        Victory
    }

    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private EnemyShooter enemyShooter;
    [SerializeField] private GameHUDController hudController;
    [SerializeField] private AttackMinigameController attackMinigame;
    [SerializeField] private FallingProjectileSpawner fallingSpawner;
    [SerializeField] private CrossingProjectileSpawner crossingSpawner;

    [Header("Phase Settings")]
    [SerializeField] private float survivalDuration = 30f;

    private GamePhase currentPhase;
    private float survivalTimer;

    private void Start()
    {
        StartSurvivalPhase();
    }

    private void Update()
    {
        if (currentPhase == GamePhase.GameOver ||
            currentPhase == GamePhase.Victory)
            return;

        if (playerHealth.IsDead)
        {
            EndGame();
            return;
        }

        if (enemyHealth.IsDead)
        {
            WinGame();
            return;
        }

        if (currentPhase == GamePhase.Survival)
        {
            UpdateSurvivalPhase();
        }
    }

    private void StartSurvivalPhase()
    {
        currentPhase = GamePhase.Survival;
        survivalTimer = 0f;

        enemyShooter.SetShootingEnabled(true);
        fallingSpawner.SetSpawningEnabled(true);
        crossingSpawner.SetSpawningEnabled(true);

        hudController.SetPhaseText("FASE: SUPERVIVENCIA");

        Debug.Log("Comienza la fase de supervivencia.");
    }

    private void UpdateSurvivalPhase()
    {
        survivalTimer += Time.deltaTime;

        if (survivalTimer >= survivalDuration)
        {
            StartAttackPhase();
        }
    }

    private void StartAttackPhase()
    {
        currentPhase = GamePhase.Attack;

        enemyShooter.SetShootingEnabled(false);
        fallingSpawner.SetSpawningEnabled(false);
        crossingSpawner.SetSpawningEnabled(false);

        hudController.SetPhaseText("FASE DE ATAQUE");

        Debug.Log("¡Comienza la fase de ataque!");

        attackMinigame.StartMinigame(EndAttackPhase);
    }

    private void EndAttackPhase()
    {
        if (currentPhase == GamePhase.GameOver ||
            currentPhase == GamePhase.Victory)
            return;

        if (enemyHealth.IsDead)
        {
            WinGame();
            return;
        }

        Debug.Log("¡Fase de ataque completada!");

        StartSurvivalPhase();
    }

    private void EndGame()
    {
        currentPhase = GamePhase.GameOver;

        enemyShooter.SetShootingEnabled(false);
        fallingSpawner.SetSpawningEnabled(false);
        crossingSpawner.SetSpawningEnabled(false);
        attackMinigame.CancelMinigame();

        hudController.SetPhaseText("GAME OVER");

        Debug.Log("La partida ha terminado.");
    }

    private void WinGame()
    {
        currentPhase = GamePhase.Victory;

        enemyShooter.SetShootingEnabled(false);
        fallingSpawner.SetSpawningEnabled(false);
        crossingSpawner.SetSpawningEnabled(false);
        attackMinigame.CancelMinigame();

        hudController.SetPhaseText("¡VICTORIA!");

        Debug.Log("¡HAS DERROTADO AL ENEMIGO!");
    }
}
