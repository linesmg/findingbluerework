using Epic.OnlineServices.Lobby;
using EpicTransport;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MultiplayerMatchSpawner : MonoBehaviour
{
    public string menuSceneName = "TotalMenu1add11";
    public static bool ShowHostLeftMatchToast = false;
    private bool wasConnectedToMatch = false;

    private void Update()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene != menuSceneName && (NetworkServer.active || NetworkClient.isConnected))
        {
            wasConnectedToMatch = true;
        }

        // Если мы были в матче, но сервер/хост оборвался — безопасно возвращаемся в меню
        if (wasConnectedToMatch && currentScene != menuSceneName && !NetworkServer.active && !NetworkClient.isConnected)
        {
            wasConnectedToMatch = false;
            ShowHostLeftMatchToast = true;
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene(menuSceneName);
            return;
        }

        if (!NetworkServer.active || currentScene == menuSceneName) return;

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

        public static void LeaveMatchToMenu(string menuScene = "TotalMenu1add11")
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

                if (!string.IsNullOrEmpty(MultiplayerMenuUI.ActiveLobbyId) && EOSManager.Initialized &&
            EOSManager.LocalUserProductID != null && EOSManager.LocalUserProductID.IsValid())
        {
            if (NetworkServer.active)
            {
                var dOpt = new DestroyLobbyOptions { LobbyId = MultiplayerMenuUI.ActiveLobbyId, LocalUserId = EOSManager.LocalUserProductID };
                EOSManager.GetLobbyInterface().DestroyLobby(ref dOpt, null, (ref DestroyLobbyCallbackInfo cb) => { });
            }
            else
            {
                var lOpt = new LeaveLobbyOptions { LobbyId = MultiplayerMenuUI.ActiveLobbyId, LocalUserId = EOSManager.LocalUserProductID };
                EOSManager.GetLobbyInterface().LeaveLobby(ref lOpt, null, (ref LeaveLobbyCallbackInfo cb) => { });
            }
        }
        MultiplayerMenuUI.ActiveLobbyId = "";
        {
            if (NetworkServer.active)
            {
                var dOpt = new DestroyLobbyOptions { LobbyId = MultiplayerMenuUI.ActiveLobbyId, LocalUserId = EOSManager.LocalUserProductID };
                EOSManager.GetLobbyInterface().DestroyLobby(ref dOpt, null, (ref DestroyLobbyCallbackInfo cb) => { });
            }
            else
            {
                var lOpt = new LeaveLobbyOptions { LobbyId = MultiplayerMenuUI.ActiveLobbyId, LocalUserId = EOSManager.LocalUserProductID };
                EOSManager.GetLobbyInterface().LeaveLobby(ref lOpt, null, (ref LeaveLobbyCallbackInfo cb) => { });
            }
            MultiplayerMenuUI.ActiveLobbyId = "";
        }

        if (NetworkManager.singleton != null)
        {
            if (NetworkServer.active && NetworkClient.isConnected)
                NetworkManager.singleton.StopHost();
            else if (NetworkClient.isConnected)
                NetworkManager.singleton.StopClient();
        }

        SceneManager.LoadScene(menuScene);
    }
}
