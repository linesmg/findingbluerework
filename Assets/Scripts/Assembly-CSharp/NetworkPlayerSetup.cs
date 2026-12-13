using Mirror;
using TMPro;
using UnityEngine;

public class NetworkPlayerSetup : NetworkBehaviour
{
    [Header("Твоя иерархия Player")]
    public GameObject rootGO; // Весь вид от 1-го лица (камеры + оружие)
    public GameObject thirdPersonWhiteMon; // Очищенный WhiteMon внутри Player
    public Renderer[] teamRenderers; // SkinnedMeshRenderer / MeshRenderer модельки WhiteMon
    public TMP_Text overheadNameText; // Опционально: ник над головой (можно оставить пустым)

    [Header("Скрипты управления на корне Player")]
    public MonoBehaviour[] localScriptsOnRoot; // RigidController, FootStepsRigidbody, M_Agent_Regular

    [SyncVar(hook = nameof(OnNicknameChanged))]
    public string syncedNickname = "Player";

    [SyncVar(hook = nameof(OnTeamChanged))]
    public int syncedTeam = 0; // 0 = Blue, 1 = Red

        public override void OnStartLocalPlayer()
    {
        if (rootGO != null) rootGO.SetActive(true);
        if (thirdPersonWhiteMon != null) thirdPersonWhiteMon.SetActive(false);
        if (overheadNameText != null) overheadNameText.gameObject.SetActive(false);

        if (localScriptsOnRoot != null)
        {
            for (int i = 0; i < localScriptsOnRoot.Length; i++)
                if (localScriptsOnRoot[i] != null) localScriptsOnRoot[i].enabled = true;
        }

        string savedNick = MultiplayerMenuUI.LocalMatchNickname;
        int savedTeam = MultiplayerMenuUI.LocalMatchTeam;
        CmdSetPlayerInfo(savedNick, savedTeam);

        string initialSpawnName = savedTeam == 1 ? "RedSpawn" : "BlueSpawn";
        GameObject initialSpawn = GameObject.Find(initialSpawnName);
        if (initialSpawn != null)
        {
            transform.position = initialSpawn.transform.position;
            transform.rotation = initialSpawn.transform.rotation;
        }

        WeaponManager wm = GetComponentInChildren<WeaponManager>(true);
        if (wm != null)
        {
            wm.eqmt1 = true;
            wm.eqmt2 = true;
            wm.weaponToSelect = 2;
            wm.DeselectWeapon();
        }
    }

    public override void OnStartClient()
    {
        if (isLocalPlayer) return;

        // Переводим капсулу вражеского игрока на слой Default (0), чтобы в неё попадали пули
        gameObject.layer = 0;

        if (rootGO != null) rootGO.SetActive(false);
        if (thirdPersonWhiteMon != null) thirdPersonWhiteMon.SetActive(true);
        if (overheadNameText != null) overheadNameText.gameObject.SetActive(true);

        if (localScriptsOnRoot != null)
        {
            for (int i = 0; i < localScriptsOnRoot.Length; i++)
                if (localScriptsOnRoot[i] != null) localScriptsOnRoot[i].enabled = false;
        }

        Rigidbody rb = GetComponent(typeof(Rigidbody)) as Rigidbody;
        if (rb != null) rb.isKinematic = true;

        ApplyVisuals(syncedNickname, syncedTeam);
    }


    [Command]
    private void CmdSetPlayerInfo(string nick, int team)
    {
        syncedNickname = nick;
        syncedTeam = team;
    }

    private void OnNicknameChanged(string oldNick, string newNick) { ApplyVisuals(newNick, syncedTeam); }
    private void OnTeamChanged(int oldTeam, int newTeam) { ApplyVisuals(syncedNickname, newTeam); }

    private void ApplyVisuals(string nick, int team)
    {
        if (overheadNameText != null)
        {
            overheadNameText.text = nick;
            overheadNameText.color = team == 0 ? new Color(0.25f, 0.65f, 1f) : new Color(1f, 0.3f, 0.3f);
        }

        if (teamRenderers != null)
        {
            Color teamColor = team == 0 ? new Color(0.15f, 0.45f, 1f) : new Color(0.95f, 0.2f, 0.2f);
            for (int i = 0; i < teamRenderers.Length; i++)
                if (teamRenderers[i] != null) teamRenderers[i].material.color = teamColor;
        }
    }
        [Command(requiresAuthority = false)]
    public void CmdDealDamageToThisPlayer(int damage)
    {
        RpcReceiveDamage(damage);
    }

    [ClientRpc]
    private void RpcReceiveDamage(int damage)
    {
        if (!isLocalPlayer) return;
        PlayerDamageNew dmg = GetComponent<PlayerDamageNew>();
        if (dmg != null)
            dmg.PlayerDamage(damage);
    }

 private int appliedTeam = -1;

 private void Update()
 {
     if (!isLocalPlayer && appliedTeam != syncedTeam)
     {
         appliedTeam = syncedTeam;
         ApplyVisuals(syncedNickname, syncedTeam);
     }
 }


}

