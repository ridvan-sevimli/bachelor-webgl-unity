using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using MoonSharp.Interpreter;
using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using LuaHardwire;
using Controller;
using Factory;
using WebCalls;

namespace Manager
{
    [DefaultExecutionOrder(-2)]
    public class GameLogicManager : MonoBehaviour
    {
        [Header("Sprite-Zuordnung (im Editor setzen)")]
        public Sprite collisionSprite;
        public Sprite startSprite;
        public Sprite endSprite;

        [Header("Debug Mode")]
        public bool showSystemLayer;

        public static GameLogicManager Instance { get; private set; }

        private Tilemap _tilemap;
        private GameObject _systemLayer;
        private Transform _avatar;
        private GameController _gameController;
        private MovementQueueManager _movementQueue;
        
        public Tilemap Tilemap => _tilemap;
        public Transform Avatar => _avatar;
        
        private static readonly Vector3Int initialVector = new(0, 0, 0);
        private Vector3Int startCell = initialVector;
        private Vector3Int endCell = initialVector;
        public HashSet<Vector3Int> BlockedCells = new();
        public GameController GameController => ComponentFactory.Ensure(ref _gameController, ComponentType.GameController, this);
        public MovementQueueManager MovementQueue => ComponentFactory.Ensure(ref _movementQueue, ComponentType.MovementQueueManager, this);
        private IInterpreter _interpreter;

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
            
            #if UNITY_EDITOR
                InitializeScene(Config.GameConfig.Level.DefaultStartLevel);
            #endif

            // reference dumped code, so it doesnt get stripped
            Wire.Initialize();
        }

        public void Start()
        {
            _interpreter = InterpreterFactory.CreateInterpreter(Language.Lua);
            
            #if UNITY_EDITOR
                if (_interpreter is InterpreterManager lua)
                {
                    lua.CreateLuaMethodSignatures();
                }
            #elif UNITY_WEBGL
                WebGLInput.captureAllKeyboardInput = false;
            #endif
        }

        public void MoveAvatar(Move move)
        {
            if (!IsReady())
            {
                Debug.LogWarning("MoveAvatarFromJS called before system ready.");
                return;
            }
            
            
            // Call OnSuccess()
            if (_tilemap.WorldToCell(_avatar.position) == endCell)
            {
                WebGLCalls webGLCalls =  GetComponent<WebGLCalls>();
                webGLCalls.TriggerSuccess();
                if (webGLCalls != null)
                {
                    webGLCalls.TriggerSuccess();
                }
            }
        }
        
        private void TeleportAvatarToStart()
        {
            TeleportAvatar(startCell);
        }
        
        private void TeleportAvatar(Vector3Int target)
        {
            GameController?.TeleportAvatar(target);
        }
        
        public void PlaySimulatedPath()
        { 
            StartCoroutine(GameController.PlaySimulation(GameController.GetSimulationPath()));
        }
        
        public bool ScanFront()
        {
            if (this.GameController == null)
            {
                return false;
            }
            
            return this.GameController.IsCellInFrontBlocked();
        }

        private void InitializeScene(int sceneIndex)
        {
            this.LoadLevelByIndex(sceneIndex, (loadedScene) =>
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

                TeleportAvatarToStart();
            });
        }

        private void RenderAllTilemapLayers(Grid gridRoot)
        {
            Tilemap[] tilemaps = gridRoot.GetComponentsInChildren<Tilemap>();

            foreach (Tilemap tm in tilemaps)
            {
                TilemapRenderer renderer = tm.GetComponent<TilemapRenderer>();
                if (renderer != null)
                {
                    // Wenn dies der _systemLayer ist, verwende showSystemLayer
                    if (tm.gameObject == _systemLayer)
                    {
                        renderer.enabled = showSystemLayer;
                    }
                    else
                    {
                        renderer.enabled = true;
                    }
                }
            }
        }

        public void RegisterSystemLayer(GameObject obj)
        {
            Debug.Log("RegisterSystemLayer...");
            if (obj == null) throw new ArgumentNullException(nameof(obj), "System layer GameObject is null.");

            _tilemap = obj.GetComponent<Tilemap>();
            if (_tilemap == null)
                throw new Exception("Tilemap component not found on system layer GameObject.");

            TilemapRenderer tilemapRenderer = obj.GetComponent<TilemapRenderer>();
            if (tilemapRenderer == null)
                throw new Exception("TilemapRenderer component not found on system layer GameObject.");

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
                        startCell = cellPosition;
                    }
                    else if (tileSprite == endSprite)
                    {
                        endCell = cellPosition;
                    }
                }
            }
            
            _systemLayer = obj;
        }

        public void RegisterAvatar(GameObject obj)
        {
            Debug.Log("RegisterAvatar");
            if (obj == null) throw new ArgumentNullException(nameof(obj), "Avatar GameObject is null.");
            _avatar = obj.transform;
        }
        
        private void LoadLevelByIndex(int newSceneIndex, Action<Scene> onSceneLoaded = null)
        {
            StartCoroutine(UnloadAllExceptBaseAndLoad(newSceneIndex, onSceneLoaded));
        }

        private IEnumerator UnloadAllExceptBaseAndLoad(int newSceneIndex, Action<Scene> onSceneLoaded)
        {
            string baseSceneName = GameConfig.Level.BaseSceneName;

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

        public bool IsReady()
        {
            return _tilemap != null &&
                   _systemLayer != null &&
                   _avatar != null;
        }

        public void SwitchLevelByIndex(int newSceneIndex)
        {
            InitializeScene(newSceneIndex);
            LoadLevelByIndex(newSceneIndex);
        }

        public void OnReset()
        {
            TeleportAvatarToStart();
            _movementQueue.ResetQueue();
        }

        public void OnRun(string code)
        {
            if (!IsReady()) return;
            try
            {
                TeleportAvatarToStart();
                _interpreter.ExecuteCode(code);
            }
            catch (ScriptRuntimeException ex)
            {
                Debug.LogError(ex);
                Debug.LogError("Lua Error: " + ex.DecoratedMessage);
            }
        }
    }
}
