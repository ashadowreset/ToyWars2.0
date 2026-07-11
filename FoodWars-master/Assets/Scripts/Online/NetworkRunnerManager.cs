using Fusion;
using Fusion.Sockets;
using UnityEngine;
using System.Collections.Generic;

public class NetworkRunnerManager : MonoBehaviour, INetworkRunnerCallbacks
{
    public static NetworkRunnerManager Instance;

    [Header("Prefab del NetworkRunner")]
    [SerializeField] private NetworkRunner networkRunnerPrefab;

    private NetworkRunner runner;
    private bool callbacksRegistered;

    public NetworkRunner Runner
    {
        get
        {
            CreateRunnerIfNeeded();
            return runner;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        CreateRunnerIfNeeded();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        UnregisterCallbacks();
    }

    // =========================================================
    // RUNNER
    // =========================================================

    private void CreateRunnerIfNeeded()
    {
        if (runner != null) return;

        if (networkRunnerPrefab == null)
        {
            Debug.LogError("NetworkRunnerManager: No hay NetworkRunner prefab asignado.");
            return;
        }
        runner = Instantiate(networkRunnerPrefab);
        runner.name = "NetworkRunner";
        DontDestroyOnLoad(runner.gameObject);
        RegisterCallbacks();
        Debug.Log($"NetworkRunner creado desde prefab: {runner.name} | " + $"ID: {runner.GetInstanceID()} | " + $"SceneManager: {runner.GetComponent<NetworkSceneManagerDefault>()}");
    }

    private void RegisterCallbacks()
    {
        if (runner == null) return;
        if (callbacksRegistered) return;
        runner.AddCallbacks(this);
        callbacksRegistered = true;
    }

    private void UnregisterCallbacks()
    {
        if (runner == null)
        {
            callbacksRegistered = false;
            return;
        }
        if (!callbacksRegistered) return;
        runner.RemoveCallbacks(this);
        callbacksRegistered = false;
    }

    public NetworkRunner GetOrCreateRunner()
    {
        CreateRunnerIfNeeded();
        return runner;
    }

    // =========================================================
    // INPUT
    // =========================================================

    public void OnInput(NetworkRunner runner,NetworkInput input)
    {
        NetworkInputData data = new NetworkInputData();
        Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal1"),Input.GetAxisRaw("Vertical1"));
        Vector2 joystick = new Vector2(Input.GetAxis("Joy1Horizontal"),Input.GetAxis("Joy1Vertical"));
        data.Move = joystick.sqrMagnitude > keyboard.sqrMagnitude ? joystick : keyboard;

        if (data.Move.sqrMagnitude > 1f) data.Move.Normalize();
        if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.Joystick1Button0)) data.Buttons.Set((int)InputButtons.Jump,true);
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.Joystick1Button2)) data.Buttons.Set((int)InputButtons.Attack,true);
        

        if (Input.GetKey(KeyCode.G) ||
            Input.GetKey(KeyCode.Joystick1Button1))
        {
            data.Buttons.Set(
                (int)InputButtons.Drop,
                true
            );
        }

        input.Set(data);
    }

    // =========================================================
    // SHUTDOWN
    // =========================================================

    public void OnShutdown(
        NetworkRunner shutdownRunner,
        ShutdownReason shutdownReason)
    {
        Debug.Log(
            $"NetworkRunner cerrado: {shutdownReason}"
        );

        if (shutdownRunner != runner)
            return;

        if (callbacksRegistered)
        {
            shutdownRunner.RemoveCallbacks(this);

            callbacksRegistered = false;
        }

        runner = null;

        if (shutdownRunner != null &&
            shutdownRunner.gameObject != null)
        {
            Destroy(shutdownRunner.gameObject);
        }
    }

    // =========================================================
    // CALLBACKS
    // =========================================================

    public void OnPlayerJoined(
        NetworkRunner runner,
        PlayerRef player)
    {
    }

    public void OnPlayerLeft(
        NetworkRunner runner,
        PlayerRef player)
    {
    }

    public void OnConnectedToServer(
        NetworkRunner runner)
    {
    }

    public void OnDisconnectedFromServer(
        NetworkRunner runner,
        NetDisconnectReason reason)
    {
    }

    public void OnConnectRequest(
        NetworkRunner runner,
        NetworkRunnerCallbackArgs.ConnectRequest request,
        byte[] token)
    {
    }

    public void OnConnectFailed(
        NetworkRunner runner,
        NetAddress remoteAddress,
        NetConnectFailedReason reason)
    {
    }

    public void OnInputMissing(
        NetworkRunner runner,
        PlayerRef player,
        NetworkInput input)
    {
    }

    public void OnSessionListUpdated(
        NetworkRunner runner,
        List<SessionInfo> sessionList)
    {
    }

    public void OnCustomAuthenticationResponse(
        NetworkRunner runner,
        Dictionary<string, object> data)
    {
    }

    public void OnHostMigration(
        NetworkRunner runner,
        HostMigrationToken hostMigrationToken)
    {
    }

    public void OnReliableDataReceived(
        NetworkRunner runner,
        PlayerRef player,
        ReliableKey key,
        System.ReadOnlySpan<byte> data)
    {
    }

    public void OnReliableDataProgress(
        NetworkRunner runner,
        PlayerRef player,
        ReliableKey key,
        float progress)
    {
    }

    public void OnSceneLoadDone(NetworkRunner runner)
    {
        Debug.Log(
            $"Scene Load Done | Runner ID: {runner.GetInstanceID()}"
        );
    }

    public void OnSceneLoadStart(NetworkRunner runner)
    {
        Debug.Log(
            $"Scene Load Start | Runner ID: {runner.GetInstanceID()}"
        );
    }

    public void OnObjectEnterAOI(
        NetworkRunner runner,
        NetworkObject obj,
        PlayerRef player)
    {
    }

    public void OnObjectExitAOI(
        NetworkRunner runner,
        NetworkObject obj,
        PlayerRef player)
    {
    }

    public void OnUserSimulationMessage(
        NetworkRunner runner,
        SimulationMessagePtr message)
    {
    }
}