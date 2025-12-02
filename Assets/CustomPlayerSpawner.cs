///-----------------------------------------------------------------
/// Author : Arthur Aillet
///-----------------------------------------------------------------

using PurrNet;
using PurrNet.Transports;
using UnityEngine;

public class CustomPlayerSpawner : PurrMonoBehaviour
{
    public GameObject playerPrefab;
    private GameObject localPlayer;

    public override void Subscribe(NetworkManager manager, bool asServer)
    {
        if (!asServer)
        {
            manager.onClientConnectionState += OnClientConnectionState;
        }
    }

    private void OnClientConnectionState(ConnectionState state) {
        Debug.Log("State: " + state + " Number of NetworkIdentity in Player: " + localPlayer.GetComponentsInChildren<NetworkIdentity>(true).Length);
    }

    public override void Unsubscribe(NetworkManager manager, bool asServer)
    {
    }

    protected void Start() {
        if (!NetworkManager.ShouldStart(NetworkManager.main.startServerFlags))
        {
            localPlayer = UnityProxy.InstantiateDirectly(playerPrefab, NetworkManager.main.gameObject.scene);        
        }
    }
}