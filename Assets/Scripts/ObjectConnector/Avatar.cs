using UnityEngine;
using Manager;

namespace ObjectConnector
{
  
    public class Avatar : MonoBehaviour
    {
        [SerializeField] private Sprite frontSprite;
        [SerializeField] private Sprite backSprite;
        [SerializeField] private Sprite leftSprite;
        [SerializeField] private Sprite rightSprite;

        private SpriteRenderer spriteRenderer;

        void Awake()
        {
            GameLogicManager.Instance.RegisterAvatar(this.gameObject);
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void RenderFace(Face face)
        {
            if (spriteRenderer == null) return;

            switch (face)
            {
                case Face.Front: spriteRenderer.sprite = frontSprite; break;
                case Face.Back: spriteRenderer.sprite = backSprite; break;
                case Face.Left: spriteRenderer.sprite = leftSprite; break;
                case Face.Right: spriteRenderer.sprite = rightSprite; break;
            }
        }
    }
}