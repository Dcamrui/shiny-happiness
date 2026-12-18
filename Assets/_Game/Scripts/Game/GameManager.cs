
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

    [Header("Minigames")]
    [SerializeField] private AttackMinigameController attackMinigame;
    [SerializeField] private BreakoutMinigameController breakoutMinigame;
    [SerializeField] private MemoryMinigameController memoryMinigame;
    [SerializeField] private ColorMinigameController colorMinigame;
    [SerializeField] private MovingTargetMinigameController movingTargetMinigame;

    private int selectedMinigame = -1;

    [Header("Projectile Spawners")]
    [SerializeField] private FallingProjectileSpawner fallingSpawner;
    [SerializeField] private CrossingProjectileSpawner crossingSpawner;

    [Header("Phase Settings")]
    [SerializeField] private float survivalDuration = 30f;

    [Header("Minigame Selection")]
    [SerializeField] private bool chooseRandomMinigame = true;

    private GamePhase currentPhase;
    private float survivalTimer;

    private void Start()
    {
        Time.timeScale = 1f;

        StartSurvivalPhase();
    }

    private void Update()
    {
        if (currentPhase == GamePhase.GameOver ||
            currentPhase == GamePhase.Victory)
        {
            return;
        }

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
        Time.timeScale = 1f;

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

        // Detener los generadores de ataques.
        enemyShooter.SetShootingEnabled(false);
        fallingSpawner.SetSpawningEnabled(false);
        crossingSpawner.SetSpawningEnabled(false);

        // Congelar el entorno 3D.
        Time.timeScale = 0f;

        hudController.SetPhaseText("FASE DE ATAQUE");

        Debug.Log("¡Comienza la fase de ataque!");

        // Número de minijuegos disponibles.
        int totalMinigames = movingTargetMinigame != null ? 5 : 4;

        // Elegir el minijuego.
        if (chooseRandomMinigame)
        {
            selectedMinigame = Random.Range(0, totalMinigames);
        }
        else
        {
            selectedMinigame = (selectedMinigame + 1) % totalMinigames;
        }

        switch (selectedMinigame)
        {
            case 0:
                Debug.Log("Minijuego seleccionado: OBJETIVOS");
                attackMinigame.StartMinigame(EndAttackPhase);
                break;

            case 1:
                Debug.Log("Minijuego seleccionado: BREAKOUT");
                breakoutMinigame.StartMinigame(EndAttackPhase);
                break;

            case 2:
                Debug.Log("Minijuego seleccionado: MEMORY");
                memoryMinigame.StartMinigame(EndAttackPhase);
                break;

            case 3:
                Debug.Log("Minijuego seleccionado: COLORES");
                colorMinigame.StartMinigame(EndAttackPhase);
                break;

            case 4:
                Debug.Log("Minijuego seleccionado: OBJETIVO MÓVIL");
                movingTargetMinigame.StartMinigame(EndAttackPhase);
                break;
        }
    }

    private void EndAttackPhase()
    {
        if (currentPhase == GamePhase.GameOver ||
            currentPhase == GamePhase.Victory)
        {
            return;
        }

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

        Time.timeScale = 1f;

        enemyShooter.SetShootingEnabled(false);
        fallingSpawner.SetSpawningEnabled(false);
        crossingSpawner.SetSpawningEnabled(false);

        attackMinigame.CancelMinigame();
        breakoutMinigame.CancelMinigame();
        memoryMinigame.CancelMinigame();
        colorMinigame.CancelMinigame();

        if (movingTargetMinigame != null)
            movingTargetMinigame.CancelMinigame();

        hudController.SetPhaseText("GAME OVER");

        Debug.Log("La partida ha terminado.");
    }

    private void WinGame()
    {
        currentPhase = GamePhase.Victory;

        Time.timeScale = 1f;

        enemyShooter.SetShootingEnabled(false);
        fallingSpawner.SetSpawningEnabled(false);
        crossingSpawner.SetSpawningEnabled(false);

        attackMinigame.CancelMinigame();
        breakoutMinigame.CancelMinigame();
        memoryMinigame.CancelMinigame();
        colorMinigame.CancelMinigame();

        if (movingTargetMinigame != null)
            movingTargetMinigame.CancelMinigame();

        hudController.SetPhaseText("¡VICTORIA!");

        Debug.Log("¡HAS DERROTADO AL ENEMIGO!");
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
