using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using Player;
using LuaHardwire;
#if UNITY_EDITOR
using MoonSharp.Interpreter.Serialization; // needed for DUMP
#endif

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
    private GameController gameController => _gameController != null ? _gameController : FindOrCreateGameController();
    private GameController _gameController;
    Script scriptEngine;
    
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
        
        // reference dumped code, so it doesnt get stripped
        Wire.Initialize();
    }

    public void Start()
    {
        UserData.RegisterAssembly();
        scriptEngine = new Script();
        //This here is the function we need to set the type to be able to instantiate. I know, it's global, but it lets us use
        //the methods and UnityEngine functions with ease from Lua.
        scriptEngine.Globals.Set("Robot", UserData.Create(ScriptableObject.CreateInstance(typeof(Robot))));

        // make hardwire dump (otherwise stuff get stripped on build)
        // then call moonsharp to generate c# class https://www.moonsharp.org/hardwire.html


        #if UNITY_EDITOR
        CreateLuaMethodSignatures();
        #endif

        LoadMapScene();
    }
#if UNITY_EDITOR
    private void CreateLuaMethodSignatures()
    {
        Table dump = UserData.GetDescriptionOfRegisteredTypes(true);
        var outpath = Application.dataPath + "/Scripts/Hardwire/LuaMethodSignatures.lua";
        print(outpath);
        System.IO.File.WriteAllText(outpath, dump.Serialize());
    }
#endif
    public void MoveAvatar(string direction)
    {
        if (!isReady())
        {
            Debug.LogWarning("MoveAvatarFromJS called before system ready.");
            return;
        }

        gameController?.MoveAvatar(direction);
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
    
    private GameController FindOrCreateGameController()
    {
        if (_gameController != null) return _gameController;

        _gameController = FindFirstObjectByType<GameController>();

        if (_gameController == null)
        {
            GameObject controllerObj = new GameObject("GameController");
            _gameController = controllerObj.AddComponent<GameController>();
        }

        if (isReady())
        {
            _gameController.Initialize(avatar, tilemap, blockedCells);
        }

        return _gameController;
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
        if (!isReady()) return;

        try
        {
            scriptEngine.DoString(code);
        }
        catch (ScriptRuntimeException ex)
        {
            Debug.LogError("Lua Error: " + ex.DecoratedMessage);
        }
    }
}


