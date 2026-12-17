using UnityEngine;
using TMPro;
using System;
using System.Collections;

public class ColorMinigameController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject colorPanel;
    [SerializeField] private Transform colorsContainer;
    [SerializeField] private ColorItem itemPrefab;
    [SerializeField] private TMP_Text instructionText;

    [Header("Game Settings")]
    [SerializeField] private int numberOfItems = 5;
    [SerializeField] private int damagePerItem = 10;
    [SerializeField] private EnemyHealth enemyHealth;

    private bool targetIsBlue;
    private bool isPlaying;
    private int correctItems;

    private Action onFinished;

    public void StartMinigame(Action callback)
    {
        CancelMinigame();

        onFinished = callback;
        correctItems = 0;
        isPlaying = true;

        // Seleccionar el color objetivo aleatoriamente.
        targetIsBlue = UnityEngine.Random.value < 0.5f;

        instructionText.text = targetIsBlue
            ? "¡CAMBIA TODOS A AZUL!"
            : "¡CAMBIA TODOS A NARANJA!";

        colorPanel.SetActive(true);

        GenerateItems();
    }

    private void GenerateItems()
    {
        int incorrectItems = 0;

        for (int i = 0; i < numberOfItems; i++)
        {
            ColorItem item = Instantiate(
                itemPrefab, colorsContainer
            );

            // Seleccionar el color inicial aleatoriamente.
            bool initialIsBlue = UnityEngine.Random.value < 0.5f;

            // Evitar que todos empiecen con el color correcto.
            if (i == numberOfItems - 1 && incorrectItems == 0)
            {
                initialIsBlue = !targetIsBlue;
            }

            item.Initialize(initialIsBlue, OnItemClicked);

            if (initialIsBlue == targetIsBlue)
            {
                item.Lock();
                correctItems++;
            }
            else
            {
                incorrectItems++;
            }
        }
    }

    private void OnItemClicked(ColorItem item)
    {
        if (!isPlaying)
            return;

        if (item.IsBlue == targetIsBlue)
        {
            item.Lock();
            correctItems++;

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damagePerItem);
            }

            if (correctItems >= numberOfItems ||
                (enemyHealth != null && enemyHealth.IsDead))
            {
                isPlaying = false;
                StartCoroutine(FinishWithDelay());
            }
        }
    }

    private IEnumerator FinishWithDelay()
    {
        yield return new WaitForSecondsRealtime(0.5f);

        Action callback = onFinished;

        CancelMinigame();

        callback?.Invoke();
    }

    public void CancelMinigame()
    {
        StopAllCoroutines();

        isPlaying = false;
        correctItems = 0;
        onFinished = null;

        foreach (Transform child in colorsContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        colorPanel.SetActive(false);
    }
}