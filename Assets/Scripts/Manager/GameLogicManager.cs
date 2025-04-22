using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using MoonSharp.Interpreter;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaHardwire;
using Controller;

namespace Manager
{
    [DefaultExecutionOrder(-2)]
    public class GameLogicManager : MonoBehaviour
    {
        [Header("Sprite-Zuordnung (im Editor setzen)")]
        public Sprite collisionSprite;

        public Sprite startSprite;
        public Sprite endSprite;

        [Header("Debug Mode")] public bool showSystemLayer;

        public static GameLogicManager Instance { get; private set; }

        private Tilemap _tilemap;
        private GameObject _systemLayer;
        private Transform _avatar;

        private static readonly Vector3Int InitialVector = new(0, 0, 0);
        private Vector3Int _startCell = InitialVector;
        private Vector3Int _endCell = InitialVector;
        public HashSet<Vector3Int> BlockedCells = new();

        private GameController _gameController;
        public GameController GameController => _gameController ??= FindOrCreateGameController();

        private MovementQueueManager _movementQueue;
        public MovementQueueManager MovementQueue => _movementQueue ??= FindOrCreateMovementQueue();

        private readonly InterpreterManager _interpreterManager = new(); // no need for lazy here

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
            _interpreterManager.RegisterInterpreter("lua");
        #if !UNITY_EDITOR && UNITY_WEBGL    
            WebGLInput.captureAllKeyboardInput = false;
        #endif

        #if UNITY_EDITOR
            _interpreterManager.CreateLuaMethodSignatures();
        #endif

            InitializeScene();
        }

        public void MoveAvatar(Move move)
        {
            if (!IsReady())
            {
                Debug.LogWarning("MoveAvatarFromJS called before system ready.");
                return;
            }

            GameController?.MoveAvatar(move);
        }

        void Update()
        {
            if (_tilemap == null)
            {
                Debug.LogWarning("Tilemap not set.");
                return;
            }

            if (_systemLayer == null)
            {
                Debug.LogWarning("System layer not set.");
                return;
            }

            if (_avatar == null)
            {
                Debug.LogWarning("Avatar not set.");
                return;
            }

            Debug.Log("Szene initialisiert initialisiert.");
        }

        private void InitializeScene()
        {
            LoadLevelByIndex(1, (loadedScene) =>
            {
                GameObject[] rootObjects = loadedScene.GetRootGameObjects();
                Grid gridRoot = Array.Find(rootObjects, obj => obj.GetComponent<Grid>() != null)?.GetComponent<Grid>();

                if (gridRoot == null)
                {
                    Debug.LogError("No GameObject with a Grid component found in the loaded scene.");
                    return;
                }

                RenderAllTilemapLayers(gridRoot);

                Tilemap tilemap = gridRoot.GetComponentInChildren<Tilemap>();
                if (tilemap == null)
                {
                    Debug.LogError("No Tilemap found in the loaded Grid.");
                    return;
                }

                BoundsInt bounds = tilemap.cellBounds;
                Vector3Int centerCell = new Vector3Int(
                    bounds.x + bounds.size.x / 2,
                    bounds.y + bounds.size.y / 2,
                    0
                );
                Vector3 centerWorld = tilemap.GetCellCenterWorld(centerCell);

                Camera.main.transform.position = new Vector3(centerWorld.x, centerWorld.y - 4, -40);

                Vector3 cellSize = tilemap.layoutGrid.cellSize;
                float worldWidth = bounds.size.x * cellSize.x;
                float worldHeight = bounds.size.y * cellSize.y;

                float screenAspect = (float)Screen.width / Screen.height;
                float sizeBasedOnHeight = worldHeight / 2f;
                float sizeBasedOnWidth = (worldWidth / screenAspect) / 2f;

                float finalSize = Mathf.Max(sizeBasedOnHeight, sizeBasedOnWidth) * 1.1f;
                Camera.main.orthographicSize = finalSize;
                LoadLevelByIndex(1);
            });
        }

        private static void RenderAllTilemapLayers(Grid gridRoot)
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

        public void RegisterSystemLayer(GameObject obj)
        {
            Debug.Log("Registering registerSystemLayer...");
            if (obj == null) throw new ArgumentNullException(nameof(obj), "System layer GameObject is null.");

            _tilemap = obj.GetComponent<Tilemap>();
            if (_tilemap == null)
                throw new Exception("Tilemap component not found on system layer GameObject.");

            TilemapRenderer tilemapRenderer = obj.GetComponent<TilemapRenderer>();
            if (tilemapRenderer == null)
                throw new Exception("TilemapRenderer component not found on system layer GameObject.");

            tilemapRenderer.enabled = showSystemLayer;

            BoundsInt bounds = _tilemap.cellBounds;
            foreach (Vector3Int cellPosition in bounds.allPositionsWithin)
            {
                TileBase tileBase = _tilemap.GetTile(cellPosition);
                if (tileBase is Tile tile)
                {
                    Sprite tileSprite = tile.sprite;

                    if (tileSprite == collisionSprite)
                    {
                        BlockedCells.Add(cellPosition);
                    }
                    else if (tileSprite == startSprite)
                    {
                        _startCell = cellPosition;
                    }
                    else if (tileSprite == endSprite)
                    {
                        _endCell = cellPosition;
                    }
                }
            }

            _systemLayer = obj;
        }

        public void RegisterAvatar(GameObject obj)
        {
            Debug.Log("Registering registerAvatar...");
            if (obj == null) throw new ArgumentNullException(nameof(obj), "Avatar GameObject is null.");
            _avatar = obj.transform;
        }

        private GameController FindOrCreateGameController()
        {
            if (_gameController != null) return _gameController;

            _gameController = ComponentFactory.FindOrCreateComponent<GameController>("GameController");

            if (IsReady())
            {
                _gameController.Initialize(_avatar, _tilemap, BlockedCells);
            }

            return _gameController;
        }
        private MovementQueueManager FindOrCreateMovementQueue()
        {
            if (_movementQueue != null) return _movementQueue;

            _movementQueue = ComponentFactory.FindOrCreateComponent<MovementQueueManager>("MovementQueueManager");
            return _movementQueue;
        }
        
        private void LoadLevelByIndex(int newSceneIndex, Action<Scene> onSceneLoaded = null)
        {
            StartCoroutine(UnloadAllExceptBaseAndLoad(newSceneIndex, onSceneLoaded));
        }

        private IEnumerator UnloadAllExceptBaseAndLoad(int newSceneIndex, Action<Scene> onSceneLoaded)
        {
            string baseSceneName = "MaincScene";

            List<Scene> scenesToUnload = new();
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.name != baseSceneName && scene.isLoaded)
                {
                    scenesToUnload.Add(scene);
                }
            }

            foreach (Scene scene in scenesToUnload)
            {
                AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(scene);
                while (!unloadOp.isDone)
                    yield return null;
            }

            AsyncOperation loadOp = SceneManager.LoadSceneAsync(newSceneIndex, LoadSceneMode.Additive);
            while (!loadOp.isDone)
                yield return null;

            Scene newScene = SceneManager.GetSceneByBuildIndex(newSceneIndex);

            if (newScene.IsValid())
            {
                SceneManager.SetActiveScene(newScene);
                Debug.Log($"[SceneLoader] Loaded and set active scene: {newScene.name}");
                onSceneLoaded?.Invoke(newScene);
            }
        }

        private bool IsReady()
        {
            return _tilemap != null &&
                   _systemLayer != null &&
                   _avatar != null;
        }

        public void SwitchLevelByIndex(int newSceneIndex)
        {
            LoadLevelByIndex(newSceneIndex);
        }

        public void OnReset()
        {
            if (!IsReady()) throw new NullReferenceException("Not ready.");
        }

        public void OnRun(string code)
        {
            if (!IsReady()) return;

            try
            {
                _interpreterManager.ExecuteCode(code);
            }
            catch (ScriptRuntimeException ex)
            {
                Debug.LogError("Lua Error: " + ex.DecoratedMessage);
            }
        }
    }
}
