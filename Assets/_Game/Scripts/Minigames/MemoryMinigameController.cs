using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class MemoryMinigameController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject memoryPanel;
    [SerializeField] private Transform cardsContainer;
    [SerializeField] private MemoryCard cardPrefab;

    [Header("Card Images")]
    [SerializeField] private Sprite backSprite;
    [SerializeField] private Sprite[] frontSprites;

    [Header("Game Settings")]
    [SerializeField] private int damagePerPair = 10;
    [SerializeField] private float hideDelay = 1f;
    [SerializeField] private EnemyHealth enemyHealth;

    private MemoryCard firstCard;
    private MemoryCard secondCard;

    private int matchedPairs;
    private bool isChecking;
    private bool isPlaying;

    private Action onFinished;

    public void StartMinigame(Action callback)
    {
        CancelMinigame();

        onFinished = callback;
        matchedPairs = 0;
        isChecking = false;
        isPlaying = true;

        firstCard = null;
        secondCard = null;

        memoryPanel.SetActive(true);

        GenerateCards();
    }

    private void GenerateCards()
    {
        List<int> cardIDs = new List<int>();

        for (int i = 0; i < frontSprites.Length; i++)
        {
            cardIDs.Add(i);
            cardIDs.Add(i);
        }

        // Distribuir las cartas aleatoriamente
        for (int i = cardIDs.Count - 1; i > 0; i--)
        {
            int randomIndex = UnityEngine.Random.Range(0, i + 1);

            int temp = cardIDs[i];
            cardIDs[i] = cardIDs[randomIndex];
            cardIDs[randomIndex] = temp;
        }

        foreach (int id in cardIDs)
        {
            MemoryCard card = Instantiate(
                cardPrefab, cardsContainer
            );

            card.Initialize(
                id,
                frontSprites[id],
                backSprite,
                OnCardSelected
            );
        }
    }

    private void OnCardSelected(MemoryCard card)
    {
        if (!isPlaying || isChecking)
            return;

        card.Reveal();

        if (firstCard == null)
        {
            firstCard = card;
            return;
        }

        secondCard = card;
        isChecking = true;

        StartCoroutine(CheckPair());
    }

    private IEnumerator CheckPair()
    {
        if (firstCard.CardID == secondCard.CardID)
        {
            firstCard.Match();
            secondCard.Match();

            matchedPairs++;
            SoundManager.Reproducir(Sonido.ObjetivoMinijuego);

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damagePerPair);
            }

            yield return new WaitForSecondsRealtime(0.5f);

            if (matchedPairs == frontSprites.Length ||
                (enemyHealth != null && enemyHealth.IsDead))
            {
                FinishMinigame();
                yield break;
            }
        }
        else
        {
            yield return new WaitForSecondsRealtime(hideDelay);

            firstCard.Hide();
            secondCard.Hide();
        }

        firstCard = null;
        secondCard = null;
        isChecking = false;
    }

    private void FinishMinigame()
    {
        Action callback = onFinished;

        CancelMinigame();

        callback?.Invoke();
    }

    public void CancelMinigame()
    {
        StopAllCoroutines();

        isPlaying = false;
        isChecking = false;

        firstCard = null;
        secondCard = null;
        onFinished = null;

        foreach (Transform child in cardsContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        memoryPanel.SetActive(false);
    }
}