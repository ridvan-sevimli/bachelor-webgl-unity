using UnityEngine;
using Manager;

namespace ObjectConnector
{
    public class SystemLayer : MonoBehaviour
    {
        void Awake()
        {
            GameLogicManager.Instance.registerSystemLayer(this.gameObject);
        }
    }
}