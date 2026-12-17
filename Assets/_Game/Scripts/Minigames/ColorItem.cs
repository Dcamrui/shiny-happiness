using UnityEngine;
using UnityEngine.UI;
using System;

public class ColorItem : MonoBehaviour
{
    [SerializeField] private Image itemImage;
    [SerializeField] private Button itemButton;

    [Header("Sprites")]
    [SerializeField] private Sprite blueSprite;
    [SerializeField] private Sprite orangeSprite;

    public bool IsBlue { get; private set; }

    private Action<ColorItem> onItemClicked;

    public void Initialize(bool isBlue, Action<ColorItem> callback)
    {
        IsBlue = isBlue;
        onItemClicked = callback;

        itemButton.interactable = true;

        itemButton.onClick.RemoveAllListeners();
        itemButton.onClick.AddListener(ChangeColor);

        UpdateImage();
    }

    private void ChangeColor()
    {
        IsBlue = !IsBlue;

        UpdateImage();

        onItemClicked?.Invoke(this);
    }

    private void UpdateImage()
    {
        itemImage.sprite = IsBlue ? blueSprite : orangeSprite;
    }

    public void Lock()
    {
        itemButton.interactable = false;
    }
}