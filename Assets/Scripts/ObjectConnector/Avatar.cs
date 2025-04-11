using UnityEngine;

public class Avatar : MonoBehaviour
{
    void Awake()
    {
        GameLogicManager.Instance.registerAvatar(this.gameObject);
    }
}