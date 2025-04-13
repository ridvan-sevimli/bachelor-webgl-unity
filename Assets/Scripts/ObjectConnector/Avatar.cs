using UnityEngine;

using UnityEngine;

public class Avatar : MonoBehaviour
{
    [SerializeField] private Sprite frontSprite;
    [SerializeField] private Sprite backSprite;
    [SerializeField] private Sprite leftSprite;
    [SerializeField] private Sprite rightSprite;

    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        GameLogicManager.Instance.registerAvatar(this.gameObject);
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Face(string direction)
    {
        if (spriteRenderer == null) return;

        switch (direction)
        {
            case "front": spriteRenderer.sprite = frontSprite; break;
            case "back": spriteRenderer.sprite = backSprite; break;
            case "left": spriteRenderer.sprite = leftSprite; break;
            case "right": spriteRenderer.sprite = rightSprite; break;
        }
    }
}