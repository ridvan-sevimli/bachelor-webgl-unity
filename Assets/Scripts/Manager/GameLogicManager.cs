using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEngine.UI;
using MoonSharp.Interpreter;
using System;
using System.Collections;
using System.Collections.Generic;

[DefaultExecutionOrder(-2)]
public class GameLogicManager : MonoBehaviour
{
    [Header("Sprite-Zuordnung (im Editor setzen)")]
    public Sprite collisionSprite;
    public Sprite startSprite;
    public Sprite endSprite;

    [Header("Debug Mode")]
    public bool showSystemLayer = false; 
    //public SceneAsset currentScene;

    public static GameLogicManager Instance { get; private set; }
    
    private Tilemap tilemap = null;
    private GameObject systemLayer = null;
    private Transform avatar = null;

    private static readonly Vector3Int initialVector = new(0, 0, 0);
    private Vector3Int startCell = initialVector;
    private Vector3Int endCell = initialVector;
    public HashSet<Vector3Int> blockedCells = new();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Start()
    {
        LoadMapScene();
    }
    
    public void MoveAvatarFromJS(string direction)
    {
        if (!isReady())
        {
            Debug.LogWarning("MoveAvatarFromJS called before system ready.");
            return;
        }

        Vector3Int targetCell = tilemap.WorldToCell(avatar.position);

        switch (direction.ToLower())
        {
            case "up":
                targetCell += Vector3Int.up;
                break;
            case "down":
                targetCell += Vector3Int.down;
                break;
            case "left":
                targetCell += Vector3Int.left;
                break;
            case "right":
                targetCell += Vector3Int.right;
                break;
            default:
                Debug.LogWarning($"Unbekannter Befehl aus JS: '{direction}'");
                return;
        }

        if (blockedCells.Contains(targetCell))
        {
            Debug.Log($"Bewegung blockiert: {targetCell}");
            return;
        }
        
        moveAvatar(targetCell);
    }
    
    void Update()
    {
        if (tilemap == null)
        {
            Debug.LogWarning("Tilemap not set.");
            return;
        }

        if (systemLayer == null)
        {
            Debug.LogWarning("System layer not set.");
            return;
        }

        if (avatar == null)
        {
            Debug.LogWarning("Avatar not set.");
            return;
        }
        
        Debug.Log("Szene initialisiert initialisiert.");
    }

    private void LoadMapScene()
    {
        string szenenName = "BasicMap";

        SceneManager.LoadSceneAsync(szenenName, LoadSceneMode.Additive).completed += (op) =>
        {
            Scene loadedScene = SceneManager.GetSceneByName(szenenName);
            GameObject[] rootObjects = loadedScene.GetRootGameObjects();

            Grid gridRoot = Array.Find(rootObjects, obj => obj.GetComponent<Grid>() != null)?.GetComponent<Grid>();

            if (gridRoot == null)
            {
                throw new Exception("No GameObject with a Grid component found in the loaded scene.");
            }

            renderAllTilemapLayers(gridRoot);

            Tilemap tilemap = gridRoot.GetComponentInChildren<Tilemap>();
            if (tilemap == null)
            {
                throw new Exception("No Tilemap found in the loaded Grid.");
            }

            BoundsInt bounds = tilemap.cellBounds;

            Vector3Int centerCell = new Vector3Int(
                bounds.x + bounds.size.x / 2,
                bounds.y + bounds.size.y / 2,
                0
            );
            Vector3 centerWorld = tilemap.GetCellCenterWorld(centerCell);

            // Kamera auf das Zentrum der Map setzen
            Camera.main.transform.position = new Vector3(centerWorld.x, centerWorld.y-4, -40);

            // Tilemap-Größe in Weltkoordinaten berechnen
            Vector3 cellSize = tilemap.layoutGrid.cellSize;
            float worldWidth = bounds.size.x * cellSize.x;
            float worldHeight = bounds.size.y * cellSize.y;

            // Seitenverhältnis Bildschirm
            float screenAspect = (float)Screen.width / Screen.height;

            // Benötigte OrthographicSize berechnen
            float sizeBasedOnHeight = worldHeight / 2f;
            float sizeBasedOnWidth = (worldWidth / screenAspect) / 2f;

            // Die größere von beiden nehmen, damit alles reinpasst
            float finalSize = Mathf.Max(sizeBasedOnHeight, sizeBasedOnWidth);

            // Optional etwas Puffer (10 %)
            finalSize *= 1.1f;

            Camera.main.orthographicSize = finalSize;

            SceneManager.SetActiveScene(loadedScene);
        };
    }

    private void renderAllTilemapLayers(Grid gridRoot)
    {
        Tilemap[] tilemaps = gridRoot.GetComponentsInChildren<Tilemap>();

        foreach (Tilemap tm in tilemaps)
        {
            TilemapRenderer renderer = tm.GetComponent<TilemapRenderer>();
            if (renderer != null)
            {
                renderer.enabled = true;
            }
        }
    }

    public void registerSystemLayer(GameObject obj)
    {
        Debug.Log("Registering registerSystemLayer...");
        if (obj == null) throw new ArgumentNullException(nameof(obj), "System layer GameObject is null.");

        tilemap = obj.GetComponent<Tilemap>();
        if (tilemap == null)
            throw new Exception("Tilemap component not found on system layer GameObject.");

        TilemapRenderer renderer = obj.GetComponent<TilemapRenderer>();
        if (renderer == null)
            throw new Exception("TilemapRenderer component not found on system layer GameObject.");

        renderer.enabled = showSystemLayer;

        BoundsInt bounds = tilemap.cellBounds;
        foreach (Vector3Int cellPosition in bounds.allPositionsWithin)
        {
            TileBase tileBase = tilemap.GetTile(cellPosition);
            if (tileBase is Tile tile)
            {
                Sprite tileSprite = tile.sprite;

                if (tileSprite == collisionSprite)
                {
                    blockedCells.Add(cellPosition);
                }
                else if (tileSprite == startSprite)
                {
                    startCell = cellPosition;
                }
                else if (tileSprite == endSprite)
                {
                    endCell = cellPosition;
                }
            }
        }

        systemLayer = obj;
    }
    
    public void registerAvatar(GameObject obj)
    {
        Debug.Log("Registering registerAvatar...");
        if (obj == null) throw new ArgumentNullException(nameof(obj), "Avatar GameObject is null.");
        avatar = obj.transform;
    }

    private void moveAvatar(Vector3Int cellPosition)
    {
        if (!isReady()) throw new NullReferenceException("Not ready.");
        
        avatar.position = tilemap.GetCellCenterWorld(cellPosition);
    }

    private bool isReady()
    {
        return tilemap != null &&
               systemLayer != null &&
               avatar != null;
    }

    public void onReset()
    {
        if (!isReady()) throw new NullReferenceException("Not ready.");
        // moveAvatar(startCell);
    }

    public void onRun(string code)
    {
        // TODO
    }
}
