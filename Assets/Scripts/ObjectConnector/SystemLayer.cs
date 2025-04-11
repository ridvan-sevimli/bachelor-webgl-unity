using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class SystemLayer : MonoBehaviour
{
    void Awake()
    {
        GameLogicManager.Instance.registerSystemLayer(this.gameObject);
    }
}