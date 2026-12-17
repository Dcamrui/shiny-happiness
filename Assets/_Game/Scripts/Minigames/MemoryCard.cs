using UnityEngine;
using UnityEngine.UI;
using System;

public class MemoryCard : MonoBehaviour
{
    [SerializeField] private Image cardImage;
    [SerializeField] private Button cardButton;

    private Sprite frontSprite;
    private Sprite backSprite;

    public int CardID { get; private set; }
    public bool IsRevealed { get; private set; }
    public bool IsMatched { get; private set; }

    private Action<MemoryCard> onCardClicked;

    public void Initialize(int id, Sprite front, Sprite back,
                           Action<MemoryCard> callback)
    {
        CardID = id;
        frontSprite = front;
        backSprite = back;
        onCardClicked = callback;

        IsMatched = false;

        Hide();

        cardButton.onClick.RemoveAllListeners();
        cardButton.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        if (IsRevealed || IsMatched)
            return;

        onCardClicked?.Invoke(this);
    }

    public void Reveal()
    {
        cardImage.sprite = frontSprite;
        IsRevealed = true;
        cardButton.interactable = false;
    }

    public void Hide()
    {
        cardImage.sprite = backSprite;
        IsRevealed = false;
        cardButton.interactable = true;
    }

    public void Match()
    {
        IsMatched = true;
        Reveal();
    }
}