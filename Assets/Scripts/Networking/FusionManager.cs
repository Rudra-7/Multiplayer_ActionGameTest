using UnityEngine;
using UnityEngine.AddressableAssets;
using Fusion;
using Fusion.Sockets;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System;
using UnityEngine.InputSystem;
using UnityEngine.ResourceManagement.AsyncOperations;
using System.Threading.Tasks;
using System.Collections;
using NUnit.Framework;

public class FusionManager : SimulationBehaviour, INetworkRunnerCallbacks , IBeforeUpdate
{   
    public static FusionManager Instance { get; private set; }
    [Header("Public Open Variables")]
    public Logger logger;

    [Header("Private Serializable Variables")]
    //[SerializeField] private AssetReference playerPrefabAddress;
    [SerializeField] private NetworkPrefabRef playerPrefab;
    [SerializeField] public InputSystem_Actions inputActions;

    // private variables 
    private Dictionary<PlayerRef, NetworkObject> spawnedPlayers = new Dictionary<PlayerRef, NetworkObject>();
    private NetworkRunner runner;
    private bool IsEnvironmentLoaded = false;
    private List<PlayerRef> waitingPlayers = new List<PlayerRef>();

    // private input variables
    private bool resetInput;
    private NetworkInputData accumulatedInput;

    private void Awake()
    {
        if(Instance == null)
            Instance = this;
        
            
        // if(runner == null)
        //     runner = gameObject.AddComponent<NetworkRunner>();

        if(inputActions == null)
            inputActions = new InputSystem_Actions();

          // Disable touch simulation as mouse on mobile
    #if UNITY_ANDROID || UNITY_IOS
    if(Mouse.current != null)
        InputSystem.DisableDevice(Mouse.current);
        UnityEngine.InputSystem.EnhancedTouch.EnhancedTouchSupport.Enable();
        // Disable mouse delta from being affected by touch
        InputSystem.settings.SetInternalFeatureFlag("DISABLE_SHORTCUT_SUPPORT", true);
    #endif
        
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    public async void StartGame(GameMode mode)
    {
        logger.Log("Starting Game");
       
        try
        {
            runner = gameObject.AddComponent<NetworkRunner>();
            runner.ProvideInput = true;

            // Network Scene info for future
            var sceneRef = SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex);
            var sceneInfo = new NetworkSceneInfo();
            if (sceneRef.IsValid)
            {
                sceneInfo.AddSceneRef(sceneRef, LoadSceneMode.Additive);
            }

            // strat game as host or client
            await runner.StartGame(new StartGameArgs
            {
                GameMode = mode,
                SessionName = "Test",
                SceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>(),
                Scene = sceneRef,
            });

            
        }
        catch (Exception e)
        {
            logger.Log("Start Game Error: " +e.Message);
        }

    }

    public async void LoadGameScene(NetworkRunner runner, PlayerRef player)
    {
        if(runner.IsServer || runner.IsSinglePlayer)
        {
            LoadingScreenManager.Instance.ShowLoadingScreen("Loading Game Scene");

            await runner.LoadScene(ResourceHandler.GameScene, LoadSceneMode.Single);
            
            //SpawnPlayer(runner, player);
           
        }
        await LoadEnvironmentAndSpawnPlayers(runner, player);
    }
     private async Task LoadEnvironmentAndSpawnPlayers(NetworkRunner runner, PlayerRef player)
    {
        if(!IsEnvironmentLoaded)
        {
            logger.Log("Loading environment before spawning players...");
            LoadingScreenManager.Instance?.UpdateLoadingText("Downloading Environment from Server...");
            
            //Load environment asynchronously with progress
            GameObject environment = await AddressableLoader.Instance.LoadAsyncEnvironment();
            
            if(environment != null)
            {
                logger.Log("Environment loaded successfully!");
                IsEnvironmentLoaded = true;
                
            }
            else
            {
                logger.LogError("Failed to load environment!");
                LoadingScreenManager.Instance?.HideLoadingScreen();
                return;
            }
        }
        
        // Now spawn the player
        LoadingScreenManager.Instance?.UpdateLoadingText("Spawning Players...");
        SpawnPlayer(runner, player);
        
        //Spawn any queued players
        foreach(var waitingPlayer in waitingPlayers)
        {
            SpawnPlayer(runner, waitingPlayer);
        }
        waitingPlayers.Clear();
        
        // Hide loading screen
        LoadingScreenManager.Instance?.HideLoadingScreen();
    }


    public async void SpawnPlayer(NetworkRunner runner, PlayerRef player)
    {
        if(runner.IsServer || runner.IsSinglePlayer)
        {
            // copied code for random sapwn point for player to sapwn
            Vector3 spawnPosition = new Vector3(0, 15, 0);
            NetworkObject networkPlayerObject = runner.Spawn(playerPrefab, spawnPosition, Quaternion.identity, player);
            if(networkPlayerObject != null)
            {
                runner.SetPlayerObject(player, networkPlayerObject);

                    
                Player playerScript = networkPlayerObject.GetComponent<Player>();
                if(playerScript != null)
                {
                    playerScript.SetPlayerName($"Player {player.PlayerId }");
            
                }
                spawnedPlayers.Add(player, networkPlayerObject);
                logger.Log($"Player {player} joined");
            }
            else
            {
                logger.Log($"Failed to spawn player No networkObject Spawned{networkPlayerObject}");
            }
        
        }
    }


    #region Input

    void IBeforeUpdate.BeforeUpdate()
    {
        if (resetInput)
        {
            resetInput = false;
            accumulatedInput = default;
        }
        NetworkButtons buttons = default;

        if(inputActions!= null)
        {
            Vector2 mouseDelta = inputActions.Player.Look.ReadValue<Vector2>();
            Vector2 lookRotationDelta = new (-mouseDelta.y, mouseDelta.x);
            accumulatedInput.LookDelta += lookRotationDelta;
        }

        if(inputActions != null)
        {
            Vector3 moveInput = inputActions.Player.Move.ReadValue<Vector2>();
            accumulatedInput.Direction = new Vector3(moveInput.x, moveInput.y);
            buttons.Set(InputButtons.Attack, inputActions.Player.Attack.IsPressed());
        }
        accumulatedInput.Buttons = new NetworkButtons(accumulatedInput.Buttons.Bits | buttons.Bits);

    }

    #endregion


    #region INetworkRunnerCallbacks
    public void OnConnectedToServer(NetworkRunner runner)
    {
        logger.Log("Connected to server");
    }

    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
    {
        logger.Log($"Connect Failed: {reason}");
        MenuUIManager uIManager = GameObject.Find("MenuUIManager").GetComponent<MenuUIManager>();
        uIManager.ShowMenuErrorAndHid($"Connect Failed: {reason}");
    }

    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token)
    {
       
    }

    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data)
    {
    }

    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
    {
        logger.Log($"Connect Request: {reason}");
        MenuUIManager uIManager = GameObject.Find("MenuUIManager").GetComponent<MenuUIManager>();
        uIManager.ShowMenuErrorAndHid($"Disconnected from Server: {reason}");
    }

    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken)
    {
    }

    public void OnInput(NetworkRunner runner, NetworkInput input)
    {
        accumulatedInput.Direction.Normalize();
        input.Set(accumulatedInput);
        resetInput = true;

        // reset imidiately for not accumulating look input
        accumulatedInput.LookDelta = default;
    }

    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input)
    {
    }

    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
    {
    }

    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
    {
    }

    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        if(runner.IsServer && spawnedPlayers.Count == 0)
        {
            LoadGameScene(runner, player);
        }
        else
        {
            if(IsEnvironmentLoaded)
            {
    
                SpawnPlayer(runner, player);
            }
            else
            {
                if(!waitingPlayers.Contains(player))
                {
                    waitingPlayers.Add(player);
                }
            }
        }
        
        
    }

    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        logger.Log($"Player {player} left");
        if(spawnedPlayers.TryGetValue(player, out NetworkObject networkPlayerObject))
        {
            runner.Despawn(networkPlayerObject);
            spawnedPlayers.Remove(player);
        }
    }

    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress)
    {
    }

    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data)
    {
    }

    public void OnSceneLoadDone(NetworkRunner runner)
    {
        // if(!IsEnvironmentLoaded )
        //     StartCoroutine(IE_LoadEnvironmentOnThisClient());
       
    }

    public void OnSceneLoadStart(NetworkRunner runner)
    {
        
        
    }

    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
    {
    }

    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message)
    {
    }

    #endregion
}
