using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BreakoutMinigameController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject breakoutPanel;
    [SerializeField] private RectTransform playArea;
    [SerializeField] private RectTransform paddle;
    [SerializeField] private RectTransform ball;
    [SerializeField] private RectTransform target;
    [SerializeField] private Image ballImage;
    [SerializeField] private Image targetImage;
    [SerializeField] private TMP_Text instructionsText;
    [SerializeField] private TMP_Text blocksCounter;
    [SerializeField] private TMP_Text targetCounter;

    [Header("Fixed Blocks")]
    [SerializeField] private RectTransform[] blockObjects;

    [Header("Ball Sprites")]
    [SerializeField] private Sprite ballAscendingSprite;
    [SerializeField] private Sprite ballDescendingSprite;
    [SerializeField] private Sprite ballImpactSprite;

    [Header("Target Sprites")]
    [SerializeField] private Sprite targetNormalSprite;
    [SerializeField] private Sprite targetDamagedSprite;

    [Header("Movement")]
    [SerializeField] private float paddleSpeed = 650f;
    [SerializeField] private float paddleStartY = -189f;
    [SerializeField] private float ballSpeed = 550f;
    [SerializeField] private float launchAngle = 0.25f;

    [Header("Hitboxes")]
    [SerializeField, Range(0.5f, 1.2f)]
    private float ballHitboxScale = 0.85f;

    [SerializeField, Range(0.5f, 1.2f)]
    private float targetHitboxScale = 0.85f;

    [SerializeField, Range(0.5f, 1.2f)]
    private float blockHitboxScale = 0.90f;

    [SerializeField]
    private Vector2 paddleHitboxSize = new Vector2(120f, 22f);

    [Header("Impact Appearance")]
    [SerializeField] private float impactDelay = 1f;
    [SerializeField] private float impactDuration = 1f;
    [SerializeField] private float targetAppearanceDelay = 1f;

    [Header("Target Health")]
    [SerializeField] private int targetInitialHits = 5;
    [SerializeField] private int enemyDamage = 10;

    private readonly List<RectTransform> remainingBlocks =
        new List<RectTransform>();

    private Action onCompleted;
    private EnemyHealth enemyHealth;

    private Vector2 ballPosition;
    private Vector2 ballVelocity;

    private float ballRadius;
    private float targetRadius;
    private float paddleY;

    private float impactTimer;
    private float impactDisplayTimer;
    private float targetTimer;

    private int targetHits;

    private bool gameRunning;
    private bool ballLaunched;
    private bool targetCanBeHit = true;
    private bool impactActive;
    private bool targetAppearancePending;

    private float LeftLimit =>
        playArea.rect.xMin + ballRadius;

    private float RightLimit =>
        playArea.rect.xMax - ballRadius;

    private float TopLimit =>
        playArea.rect.yMax - ballRadius;

    private float BottomLimit =>
        playArea.rect.yMin - ballRadius;

    [Header("Target Impact Animation")]
    [SerializeField] private float targetImpactScale = 1.5f;
    [SerializeField] private float targetImpactDuration = 0.3f;

    private Vector3 originalTargetScale;
    private Coroutine targetImpactCoroutine;

    private IEnumerator AnimateTargetImpact()
    {
        target.localScale = originalTargetScale * targetImpactScale;

        float elapsed = 0f;

        while (elapsed < targetImpactDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            target.localScale = Vector3.Lerp(
                originalTargetScale * targetImpactScale,
                originalTargetScale,
                elapsed / targetImpactDuration
            );

            yield return null;
        }

        target.localScale = originalTargetScale;
        targetImpactCoroutine = null;
    }
    // --------------------------------------------------
    // INICIO
    // --------------------------------------------------

    private void Awake()
    {
        originalTargetScale = target.localScale;
        if (breakoutPanel != null)
            breakoutPanel.SetActive(false);

        enemyHealth = FindFirstObjectByType<EnemyHealth>();

        if (ballImage == null && ball != null)
            ballImage = ball.GetComponent<Image>();

        if (targetImage == null && target != null)
            targetImage = target.GetComponent<Image>();
    }

    public void StartMinigame(Action callback)
    {
        if (breakoutPanel == null ||
            playArea == null ||
            paddle == null ||
            ball == null ||
            target == null)
        {
            Debug.LogError(
                "Breakout: faltan referencias en el Inspector."
            );
            return;
        }

        if (blockObjects == null || blockObjects.Length == 0)
        {
            Debug.LogError("Breakout: no hay bloques asignados.");
            return;
        }

        onCompleted = callback;

        // Pausar el juego principal.
        Time.timeScale = 0f;

        breakoutPanel.SetActive(true);
        Canvas.ForceUpdateCanvases();

        if (ballImage == null)
            ballImage = ball.GetComponent<Image>();

        if (targetImage == null)
            targetImage = target.GetComponent<Image>();

        // Calcular hitboxes.
        ballRadius = Mathf.Min(
            ball.rect.width,
            ball.rect.height
        ) * 0.5f * ballHitboxScale;

        targetRadius = Mathf.Min(
            target.rect.width,
            target.rect.height
        ) * 0.5f * targetHitboxScale;

        // Colocar la barra.
        paddleY = Mathf.Clamp(
            paddleStartY,
            playArea.rect.yMin + paddle.rect.height * 0.5f,
            playArea.rect.yMax - paddle.rect.height * 0.5f
        );

        paddle.anchoredPosition = new Vector2(0f, paddleY);

        ResetBlocks();
        ResetTarget();
        ResetBall();

        gameRunning = true;

        if (instructionsText != null)
            instructionsText.text = "MUEVE LA BARRA Y PULSA ESPACIO";

        UpdateCounters();

        Debug.Log("Comienza el minijuego Breakout.");
    }

    private void Update()
    {
        if (!gameRunning)
            return;

        float dt = Time.unscaledDeltaTime;

        UpdateAppearances(dt);
        MovePaddle(dt);

        // Bola esperando el lanzamiento.
        if (!ballLaunched)
        {
            FollowPaddle();

            if (Input.GetKeyDown(KeyCode.Space))
                LaunchBall();

            return;
        }

        MoveBall(dt);
        UpdateBallSprite();
    }

    // --------------------------------------------------
    // BARRA
    // --------------------------------------------------

    private void MovePaddle(float dt)
    {
        float direction = 0f;

        if (Input.GetKey(KeyCode.LeftArrow))
            direction--;

        if (Input.GetKey(KeyCode.RightArrow))
            direction++;

        Vector2 position = paddle.anchoredPosition;

        position.x += direction * paddleSpeed * dt;

        float halfWidth = paddle.rect.width * 0.5f;

        position.x = Mathf.Clamp(
            position.x,
            playArea.rect.xMin + halfWidth,
            playArea.rect.xMax - halfWidth
        );

        position.y = paddleY;

        paddle.anchoredPosition = position;
    }

    // Hitbox rectangular ajustable de la barra.
    private Rect GetPaddleHitbox()
    {
        Vector2 size = new Vector2(
            Mathf.Clamp(paddleHitboxSize.x, 0f, paddle.rect.width),
            Mathf.Clamp(paddleHitboxSize.y, 0f, paddle.rect.height)
        );

        Vector2 center = paddle.anchoredPosition;

        return new Rect(
            center.x - size.x * 0.5f,
            center.y - size.y * 0.5f,
            size.x,
            size.y
        );
    }

    private void FollowPaddle()
    {
        ballPosition = new Vector2(
            paddle.anchoredPosition.x,
            paddleY +
            paddle.rect.height * 0.5f +
            ballRadius + 2f
        );

        ball.anchoredPosition = ballPosition;
    }

    // --------------------------------------------------
    // LANZAMIENTO DE LA BOLA
    // --------------------------------------------------

    private void LaunchBall()
    {
        if (ballLaunched)
            return;

        ballLaunched = true;

        float x = UnityEngine.Random.Range(
            -launchAngle,
            launchAngle
        );

        ballVelocity = new Vector2(x, 1f).normalized * ballSpeed;

        if (instructionsText != null)
            instructionsText.text = "¡ALCANZA EL OBJETIVO!";
    }

    // --------------------------------------------------
    // MOVIMIENTO DE LA BOLA
    // --------------------------------------------------

    private void MoveBall(float dt)
    {
        float distance = ballVelocity.magnitude * dt;

        int steps = Mathf.Max(
            1,
            Mathf.CeilToInt(
                distance / Mathf.Max(4f, ballRadius * 0.5f)
            )
        );

        float stepTime = dt / steps;

        for (int i = 0; i < steps; i++)
        {
            if (!gameRunning)
                return;

            Vector2 previous = ballPosition;

            ballPosition += ballVelocity * stepTime;

            // Pared izquierda.
            if (ballPosition.x < LeftLimit)
            {
                ballPosition.x = LeftLimit;
                ballVelocity.x = Mathf.Abs(ballVelocity.x);
                RegisterImpact();
            }

            // Pared derecha.
            else if (ballPosition.x > RightLimit)
            {
                ballPosition.x = RightLimit;
                ballVelocity.x = -Mathf.Abs(ballVelocity.x);
                RegisterImpact();
            }

            // Techo.
            if (ballPosition.y > TopLimit)
            {
                ballPosition.y = TopLimit;
                ballVelocity.y = -Mathf.Abs(ballVelocity.y);
                RegisterImpact();
            }

            // Permitir otro impacto al alejarse del objetivo.
            if (Vector2.Distance(
                ballPosition,
                target.anchoredPosition
            ) > ballRadius + targetRadius + 2f)
            {
                targetCanBeHit = true;
            }

            CheckTargetCollision(previous);

            if (!gameRunning)
                return;

            CheckBlockCollision();
            CheckPaddleCollision();

            // La bola ha caído por debajo de la zona de juego.
            if (ballPosition.y < BottomLimit)
            {
                FinishMinigame(false);
                return;
            }
        }

        ball.anchoredPosition = ballPosition;
    }

    // --------------------------------------------------
    // HITBOXES CIRCULARES
    // --------------------------------------------------

    private bool SegmentHitsCircle(
        Vector2 start,
        Vector2 end,
        Vector2 center,
        float radius)
    {
        Vector2 segment = end - start;

        if (segment.sqrMagnitude < 0.0001f)
        {
            return (start - center).sqrMagnitude <= radius * radius;
        }

        float t = Mathf.Clamp01(
            Vector2.Dot(center - start, segment) /
            segment.sqrMagnitude
        );

        Vector2 closest = start + segment * t;

        return (closest - center).sqrMagnitude <= radius * radius;
    }

    // --------------------------------------------------
    // COLISION CON EL OBJETIVO
    // --------------------------------------------------

    private void CheckTargetCollision(Vector2 previous)
    {
        if (!targetCanBeHit ||
            ballVelocity.y <= 0f ||
            !target.gameObject.activeSelf)
        {
            return;
        }

        float combinedRadius = ballRadius + targetRadius;

        if (!SegmentHitsCircle(
            previous,
            ballPosition,
            target.anchoredPosition,
            combinedRadius))
        {
            return;
        }

        targetCanBeHit = false;

        targetHits = Mathf.Max(0, targetHits - 1);

        if (targetImpactCoroutine != null)
        {
            StopCoroutine(targetImpactCoroutine);
        }

        targetImpactCoroutine = StartCoroutine(
            AnimateTargetImpact()
        );

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(enemyDamage);
        }

        // Calcular dirección de rebote.
        Vector2 normal = (
            ballPosition - target.anchoredPosition
        ).normalized;

        if (normal.sqrMagnitude < 0.001f)
            normal = Vector2.down;

        ballPosition = target.anchoredPosition +
                       normal * (combinedRadius + 1f);

        ballVelocity = Vector2.Reflect(
            ballVelocity.normalized,
            normal
        ) * ballSpeed;

        RegisterImpact();

        // Programar cambio de apariencia del objetivo.
        targetTimer = targetAppearanceDelay;
        targetAppearancePending = true;

        UpdateCounters();

        Debug.Log(
            "Objetivo golpeado. Impactos restantes: " + targetHits
        );

        if (targetHits <= 0)
            FinishMinigame(true);
    }

    private void ResetTarget()
    {
        if (targetImpactCoroutine != null)
        {
            StopCoroutine(targetImpactCoroutine);
            targetImpactCoroutine = null;
        }

        target.localScale = originalTargetScale;
        targetHits = Mathf.Max(1, targetInitialHits);

        targetCanBeHit = true;
        targetTimer = 0f;
        targetAppearancePending = false;

        target.gameObject.SetActive(true);

        if (targetImage != null && targetNormalSprite != null)
            targetImage.sprite = targetNormalSprite;
    }

    // --------------------------------------------------
    // COLISION CON LOS BLOQUES
    // --------------------------------------------------

    private void CheckBlockCollision()
    {
        for (int i = remainingBlocks.Count - 1; i >= 0; i--)
        {
            RectTransform block = remainingBlocks[i];

            if (block == null || !block.gameObject.activeSelf)
            {
                remainingBlocks.RemoveAt(i);
                continue;
            }

            float radius = Mathf.Min(
                block.rect.width,
                block.rect.height
            ) * 0.5f * blockHitboxScale;

            Vector2 difference =
                ballPosition - block.anchoredPosition;

            float combined = ballRadius + radius;

            if (difference.sqrMagnitude > combined * combined)
                continue;

            Vector2 normal = difference.normalized;

            if (normal.sqrMagnitude < 0.001f)
                normal = Vector2.up;

            ballPosition = block.anchoredPosition +
                           normal * (combined + 1f);

            ballVelocity = Vector2.Reflect(
                ballVelocity.normalized,
                normal
            ) * ballSpeed;

            block.gameObject.SetActive(false);

            remainingBlocks.RemoveAt(i);

            RegisterImpact();
            UpdateCounters();

            return;
        }
    }

    private void ResetBlocks()
    {
        remainingBlocks.Clear();

        foreach (RectTransform block in blockObjects)
        {
            if (block == null)
                continue;

            block.gameObject.SetActive(true);
            remainingBlocks.Add(block);
        }
    }

    // --------------------------------------------------
    // COLISION CON LA BARRA
    // --------------------------------------------------

    private void CheckPaddleCollision()
    {
        if (ballVelocity.y >= 0f)
            return;

        Rect rect = GetPaddleHitbox();

        float closestX = Mathf.Clamp(
            ballPosition.x,
            rect.xMin,
            rect.xMax
        );

        float closestY = Mathf.Clamp(
            ballPosition.y,
            rect.yMin,
            rect.yMax
        );

        Vector2 closest = new Vector2(closestX, closestY);

        if ((ballPosition - closest).sqrMagnitude >
            ballRadius * ballRadius)
        {
            return;
        }

        ballPosition.y = rect.yMax + ballRadius;

        float offset = Mathf.Clamp(
            (ballPosition.x - paddle.anchoredPosition.x) /
            Mathf.Max(1f, rect.width * 0.5f),
            -1f,
            1f
        );

        ballVelocity = new Vector2(
            offset,
            1f
        ).normalized * ballSpeed;

        RegisterImpact();
    }

    // --------------------------------------------------
    // APARIENCIAS
    // --------------------------------------------------

    private void RegisterImpact()
    {
        impactTimer = impactDelay;
        impactDisplayTimer = 0f;
        impactActive = false;
    }

    private void UpdateAppearances(float dt)
    {
        // Apariencia de impacto de la bola.
        if (impactTimer > 0f)
        {
            impactTimer -= dt;

            if (impactTimer <= 0f)
            {
                impactTimer = 0f;
                impactActive = true;
                impactDisplayTimer = impactDuration;

                UpdateBallSprite();
            }
        }
        else if (impactActive)
        {
            impactDisplayTimer -= dt;

            if (impactDisplayTimer <= 0f)
            {
                impactDisplayTimer = 0f;
                impactActive = false;

                UpdateBallSprite();
            }
        }

        // Apariencia dañada del objetivo.
        if (targetAppearancePending)
        {
            targetTimer -= dt;

            if (targetTimer <= 0f)
            {
                targetTimer = 0f;
                targetAppearancePending = false;

                if (targetImage != null &&
                    targetDamagedSprite != null)
                {
                    targetImage.sprite = targetDamagedSprite;
                }
            }
        }
    }

    private void UpdateBallSprite()
    {
        if (ballImage == null)
            return;

        if (impactActive && ballImpactSprite != null)
        {
            ballImage.sprite = ballImpactSprite;
        }
        else if (!ballLaunched || ballVelocity.y < 0f)
        {
            if (ballDescendingSprite != null)
                ballImage.sprite = ballDescendingSprite;
        }
        else
        {
            if (ballAscendingSprite != null)
                ballImage.sprite = ballAscendingSprite;
        }
    }

    // --------------------------------------------------
    // REINICIAR BOLA
    // --------------------------------------------------

    private void ResetBall()
    {
        ballLaunched = false;
        ballVelocity = Vector2.zero;

        ballPosition = new Vector2(
            paddle.anchoredPosition.x,
            paddleY +
            paddle.rect.height * 0.5f +
            ballRadius + 2f
        );

        ball.anchoredPosition = ballPosition;

        impactTimer = 0f;
        impactDisplayTimer = 0f;
        impactActive = false;

        UpdateBallSprite();
    }

    // --------------------------------------------------
    // CONTADORES
    // --------------------------------------------------

    private void UpdateCounters()
    {
        if (blocksCounter != null)
        {
            blocksCounter.text =
                "BLOQUES: " + remainingBlocks.Count;
        }

        if (targetCounter != null)
        {
            targetCounter.text =
                "OBJETIVO: " + targetHits +
                " / " + Mathf.Max(1, targetInitialHits);
        }
    }

    // --------------------------------------------------
    // FINALIZAR MINIJUEGO
    // --------------------------------------------------

    private void FinishMinigame(bool targetDestroyed)
    {
        if (!gameRunning)
            return;

        gameRunning = false;
        ballLaunched = false;

        if (targetDestroyed)
        {
            Debug.Log("¡Objetivo destruido!");
        }
        else
        {
            Debug.Log(
                "Minijuego fallido: la bola ha caído."
            );
        }

        breakoutPanel.SetActive(false);

        // Reanudar el juego principal.
        Time.timeScale = 1f;

        Action callback = onCompleted;
        onCompleted = null;

        if (callback != null)
            callback();
    }

    // --------------------------------------------------
    // CANCELAR MINIJUEGO
    // --------------------------------------------------

    public void CancelMinigame()
    {
        gameRunning = false;
        ballLaunched = false;

        onCompleted = null;

        ResetBlocks();
        ResetTarget();

        if (breakoutPanel != null)
            breakoutPanel.SetActive(false);

        // Evitar que el juego quede pausado.
        Time.timeScale = 1f;
    }
}
