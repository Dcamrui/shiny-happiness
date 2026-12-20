using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AttackMinigameController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject attackPanel;
    [SerializeField] private GameObject targetPrefab;
    [SerializeField] private TMP_Text targetCounter;
    [SerializeField] private EnemyHealth enemyHealth;

    [Header("Minigame Settings")]
    [SerializeField] private int targetsToHit = 5;
    [SerializeField] private float targetMargin = 55f;
    [SerializeField] private int damagePerTarget = 10;

    private int targetsHit;
    private GameObject currentTarget;
    private Action onMinigameCompleted;

    private RectTransform panelRect;

    private void Awake()
    {
        panelRect = attackPanel.GetComponent<RectTransform>();
        attackPanel.SetActive(false);
    }

    public void StartMinigame(Action onCompleted)
    {
        onMinigameCompleted = onCompleted;
        targetsHit = 0;

        attackPanel.SetActive(true);

        UpdateCounter();
        SpawnTarget();
    }

    private void SpawnTarget()
    {
        if (currentTarget != null)
        {
            Destroy(currentTarget);
        }

        currentTarget = Instantiate(
            targetPrefab,
            attackPanel.transform
        );

        RectTransform targetRect =
            currentTarget.GetComponent<RectTransform>();

        float halfWidth = panelRect.rect.width / 2f;
        float halfHeight = panelRect.rect.height / 2f;

        float randomX = UnityEngine.Random.Range(
            -halfWidth + targetMargin,
            halfWidth - targetMargin
        );

        float randomY = UnityEngine.Random.Range(
            -halfHeight + targetMargin,
            halfHeight - 200f
        );

        targetRect.anchoredPosition = new Vector2(
            randomX,
            randomY
        );

        Button button = currentTarget.GetComponent<Button>();

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnTargetClicked);
    }

    private void OnTargetClicked()
    {
        targetsHit++;
        SoundManager.Reproducir(Sonido.ObjetivoMinijuego);

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damagePerTarget);
        }

        UpdateCounter();

        if (targetsHit >= targetsToHit)
        {
            CompleteMinigame();
        }
        else
        {
            SpawnTarget();
        }
    }

    private void UpdateCounter()
    {
        if (targetCounter != null)
        {
            targetCounter.text =
                "OBJETIVOS: " + targetsHit + " / " + targetsToHit;
        }
    }

    private void CompleteMinigame()
    {
        if (currentTarget != null)
        {
            Destroy(currentTarget);
            currentTarget = null;
        }

        attackPanel.SetActive(false);

        Debug.Log("¡Minijuego completado!");

        Action callback = onMinigameCompleted;
        onMinigameCompleted = null;

        callback?.Invoke();
    }

    public void CancelMinigame()
    {
        if (currentTarget != null)
        {
            Destroy(currentTarget);
            currentTarget = null;
        }

        onMinigameCompleted = null;
        attackPanel.SetActive(false);
    }
}
