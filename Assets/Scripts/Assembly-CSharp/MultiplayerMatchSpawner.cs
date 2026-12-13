using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MultiplayerMatchSpawner : MonoBehaviour
{
    public string menuSceneName = "TotalMenu1add11";

    private void Update()
    {
        if (!NetworkServer.active) return;
        if (SceneManager.GetActiveScene().name == menuSceneName) return;

        foreach (NetworkConnectionToClient conn in NetworkServer.connections.Values)
        {
            if (conn != null && conn.isReady && conn.identity == null)
            {
                SpawnPlayerForConnection(conn);
            }
        }
    }

    private void SpawnPlayerForConnection(NetworkConnectionToClient conn)
    {
        if (NetworkManager.singleton == null || NetworkManager.singleton.playerPrefab == null) return;

        Transform startPos = NetworkManager.singleton.GetStartPosition();
        Vector3 pos = startPos != null ? startPos.position : Vector3.up * 2f;
        Quaternion rot = startPos != null ? startPos.rotation : Quaternion.identity;

        GameObject playerObj = Instantiate(NetworkManager.singleton.playerPrefab, pos, rot);
        NetworkServer.AddPlayerForConnection(conn, playerObj);
    }
}
