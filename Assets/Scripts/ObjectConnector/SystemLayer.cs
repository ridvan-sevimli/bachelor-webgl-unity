using UnityEngine;
using Manager;

namespace ObjectConnector
{
    public class SystemLayer : MonoBehaviour
    {
        void Awake()
        {
            GameLogicManager.Instance.RegisterSystemLayer(this.gameObject);
            MakeInvisible();
        }
        
        private void MakeInvisible()
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            foreach (Renderer renderer in renderers)
            {
                renderer.enabled = false;
            }
        }
    }
}