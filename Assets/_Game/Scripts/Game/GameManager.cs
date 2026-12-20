using UnityEngine.SceneManagement;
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

    [Header("Configuracion del nivel")]
    [SerializeField] private int numeroNivel = 1;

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

        hudController.SetPhaseText("¡ESQUIVA LOS ATAQUES!");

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
                hudController.SetPhaseText("¡TOCA A PARA MATTER 5 VECES!");
                attackMinigame.StartMinigame(EndAttackPhase);
                break;

            case 1:
                Debug.Log("Minijuego seleccionado: BREAKOUT");
                hudController.SetPhaseText("¡HAZ REBOTAR A WADDLE DEE HASTA PARA MATTER!");
                breakoutMinigame.StartMinigame(EndAttackPhase);
                break;

            case 2:
                Debug.Log("Minijuego seleccionado: MEMORY");
                hudController.SetPhaseText("¡ENCUENTRA LAS PAREJAS!");
                memoryMinigame.StartMinigame(EndAttackPhase);
                break;

            case 3:
                Debug.Log("Minijuego seleccionado: COLORES");
                hudController.SetPhaseText("¡CAMBIA LOS KIRBYS DE COLOR!");
                colorMinigame.StartMinigame(EndAttackPhase);
                break;

            case 4:
                Debug.Log("Minijuego seleccionado: OBJETIVO MÓVIL");
                hudController.SetPhaseText("¡ATRAPA EL ALMA DE DRAWCIA!");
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

        PlayerPrefs.SetInt("NivelActual", numeroNivel);
        PlayerPrefs.Save();

        TransicionEscenas.Cargar("Derrota");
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
        SoundManager.Reproducir(Sonido.JefeDerrotado);

        int nivelDesbloqueado = PlayerPrefs.GetInt("NivelDesbloqueado", 1);

        int nuevoNivel = Mathf.Min(numeroNivel + 1, 3);

        PlayerPrefs.SetInt("NivelDesbloqueado",
            Mathf.Max(nivelDesbloqueado, nuevoNivel));

        PlayerPrefs.SetInt("NivelActual", numeroNivel);
        PlayerPrefs.Save();

                if (numeroNivel == 3)
        {
            TransicionEscenas.Cargar("VictoriaFinal");
        }
        else
        {
            TransicionEscenas.Cargar("Victoria");
        }
    }

    #if UNITY_EDITOR

    [ContextMenu("Prueba - Ganar nivel")]
    private void ProbarVictoria()
    {
        if (!Application.isPlaying) return;

        enemyHealth.TakeDamage(enemyHealth.MaxHealth);
    }

    [ContextMenu("Prueba - Perder nivel")]
    private void ProbarDerrota()
    {
        if (!Application.isPlaying) return;

        playerHealth.TakeDamage(playerHealth.MaxHealth);
    }

    #endif

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}