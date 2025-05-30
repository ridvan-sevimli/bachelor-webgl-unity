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

        private SpriteRenderer _spriteRenderer;

        void Awake()
        {
            GameLogicManager.Instance.RegisterAvatar(this.gameObject);
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void RenderFace(Face face)
        {
            if (_spriteRenderer == null) return;

            switch (face)
            {
                case Face.Front: _spriteRenderer.sprite = frontSprite; break;
                case Face.Back: _spriteRenderer.sprite = backSprite; break;
                case Face.Left: _spriteRenderer.sprite = leftSprite; break;
                case Face.Right: _spriteRenderer.sprite = rightSprite; break;
            }
        }
    }
}