
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MovingTargetMinigameController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject minigamePanel;
    [SerializeField] private RectTransform playArea;
    [SerializeField] private RectTransform movingTarget;
    [SerializeField] private Button targetButton;
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private TMP_Text instructionText;

    [Header("Game Settings")]
    [SerializeField] private int requiredClicks = 8;
    [SerializeField] private int enemyDamage = 25;
    [SerializeField] private float movementSpeed = 350f;

    [Tooltip("Cada clic acelera el alma este porcentaje (0.08 = +8%).")]
    [SerializeField] private float aceleracionPorClic = 0.08f;

    [Header("Efecto al acertar")]
    [SerializeField] private float escalaGolpe = 0.8f;
    [SerializeField] private float duracionGolpe = 0.12f;

    [Header("References")]
    [SerializeField] private EnemyHealth enemyHealth;

    private Vector2 movementDirection;
    private Action onCompleted;

    private int currentClicks;
    private bool isPlaying;
    private float velocidadActual;
    private float tiempoGolpe;
    private Vector3 escalaOriginal = Vector3.one;

    private float halfTargetWidth;
    private float halfTargetHeight;

    private void Awake()
    {
        if (minigamePanel != null)
            minigamePanel.SetActive(false);

        if (targetButton != null)
            targetButton.onClick.AddListener(OnTargetClicked);

        if (enemyHealth == null)
            enemyHealth = FindFirstObjectByType<EnemyHealth>();
    }

    public void StartMinigame(Action callback)
    {
        if (minigamePanel == null || playArea == null ||
            movingTarget == null || targetButton == null)
        {
            Debug.LogError("MovingTarget: faltan referencias en el Inspector.");
            return;
        }

        onCompleted = callback;
        currentClicks = 0;
        isPlaying = true;
        velocidadActual = movementSpeed;
        tiempoGolpe = 0f;
        escalaOriginal = movingTarget.localScale;

        Time.timeScale = 0f;

        minigamePanel.SetActive(true);
        Canvas.ForceUpdateCanvases();

        halfTargetWidth = movingTarget.rect.width * 0.5f;
        halfTargetHeight = movingTarget.rect.height * 0.5f;

        // Posición inicial aleatoria dentro de la pantalla.
        float startX = UnityEngine.Random.Range(
            playArea.rect.xMin + halfTargetWidth,
            playArea.rect.xMax - halfTargetWidth);

        float startY = UnityEngine.Random.Range(
            playArea.rect.yMin + halfTargetHeight,
            playArea.rect.yMax - halfTargetHeight);

        movingTarget.anchoredPosition = new Vector2(startX, startY);

        // Dirección inicial aleatoria.
        movementDirection = UnityEngine.Random.insideUnitCircle.normalized;

        if (counterText != null)
            counterText.text = "CLICKS: 0 / " + requiredClicks;

        if (instructionText != null)
            instructionText.text = "¡HAZ CLIC SOBRE EL OBJETIVO!";

        Debug.Log("Comienza el minijuego de objetivo móvil.");
    }

    private void Update()
    {
        if (!isPlaying)
            return;

        MoveTarget();
        AnimarGolpe();
    }

    private void AnimarGolpe()
    {
        if (tiempoGolpe <= 0f)
            return;

        tiempoGolpe -= Time.unscaledDeltaTime;

        float k = Mathf.Clamp01(tiempoGolpe / duracionGolpe);
        movingTarget.localScale = escalaOriginal * Mathf.Lerp(1f, escalaGolpe, k);

        if (tiempoGolpe <= 0f)
            movingTarget.localScale = escalaOriginal;
    }

    private void MoveTarget()
    {
        float dt = Time.unscaledDeltaTime;

        Vector2 position = movingTarget.anchoredPosition;

        position += movementDirection * velocidadActual * dt;

        float leftLimit = playArea.rect.xMin + halfTargetWidth;
        float rightLimit = playArea.rect.xMax - halfTargetWidth;
        float bottomLimit = playArea.rect.yMin + halfTargetHeight;
        float topLimit = playArea.rect.yMax - halfTargetHeight;

        // Rebote horizontal.
        if (position.x <= leftLimit)
        {
            position.x = leftLimit;
            movementDirection.x = Mathf.Abs(movementDirection.x);
        }
        else if (position.x >= rightLimit)
        {
            position.x = rightLimit;
            movementDirection.x = -Mathf.Abs(movementDirection.x);
        }

        // Rebote vertical.
        if (position.y <= bottomLimit)
        {
            position.y = bottomLimit;
            movementDirection.y = Mathf.Abs(movementDirection.y);
        }
        else if (position.y >= topLimit)
        {
            position.y = topLimit;
            movementDirection.y = -Mathf.Abs(movementDirection.y);
        }

        movingTarget.anchoredPosition = position;
    }

    private void OnTargetClicked()
    {
        if (!isPlaying)
            return;

        currentClicks++;
        SoundManager.Reproducir(Sonido.ObjetivoMinijuego);

        // Pequeño "golpe" visual y el alma se mueve más rápido.
        tiempoGolpe = duracionGolpe;
        velocidadActual *= 1f + aceleracionPorClic;

        // Cambiar de dirección al azar para que sea menos predecible.
        movementDirection = UnityEngine.Random.insideUnitCircle.normalized;

        if (counterText != null)
        {
            counterText.text = "CLICKS: " +
                currentClicks + " / " + requiredClicks;
        }

        if (currentClicks >= requiredClicks)
            FinishMinigame();
    }

    private void FinishMinigame()
    {
        if (!isPlaying)
            return;

        isPlaying = false;
        movingTarget.localScale = escalaOriginal;

        if (enemyHealth != null && !enemyHealth.IsDead)
        {
            enemyHealth.TakeDamage(enemyDamage);
            Debug.Log("Objetivo alcanzado. Daño aplicado: " + enemyDamage);
        }

        minigamePanel.SetActive(false);
        Time.timeScale = 1f;

        Action callback = onCompleted;
        onCompleted = null;

        callback?.Invoke();
    }

    public void CancelMinigame()
    {
        isPlaying = false;
        onCompleted = null;

        if (movingTarget != null)
            movingTarget.localScale = escalaOriginal;

        if (minigamePanel != null)
            minigamePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    private void OnDestroy()
    {
        if (targetButton != null)
            targetButton.onClick.RemoveListener(OnTargetClicked);
    }
}
