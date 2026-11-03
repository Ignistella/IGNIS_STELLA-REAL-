using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    [Header("Chest Settings")]
    [SerializeField] private Sprite openedSprite;
    [SerializeField] private string itemName = "Health Potion";

    private SpriteRenderer spriteRenderer;
    private bool isOpened = false;

    private void Awake()
    {
        // Cache the SpriteRenderer attached to this GameObject
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public bool CanInteract()
    {
        return !isOpened;
    }

    public void Interact()
    {
        if (!CanInteract()) return;

        isOpened = true;

        // Swap the sprite if an opened sprite has been assigned in the Inspector
        if (openedSprite != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = openedSprite;
        }

        Debug.Log($"Opened chest! Found: {itemName}");
    }
}