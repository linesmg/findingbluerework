using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Mirror;
using TMPro;
using UnityEngine;

public class NetworkPlayerSetup : NetworkBehaviour
{
    public static int blueKills { get; private set; }
    public static int redKills { get; private set; }
    public static event Action<int, int> OnTeamScoresChanged;

    private static int activeScoreSceneHandle = -1;

    private static readonly string[] WeaponSlotNames =
    {
        "BASEBALL BAT", "PISTOL", "AK-47", "SHOTGUN", "SNIPER RIFLE", "RPG",
        "GRENADE", "FLAMETHROWER", "FIRE SWORD", "ICE SWORD", "LASER SWORD"
    };

    [Header("Твоя иерархия Player")]
    public GameObject rootGO;
    public GameObject thirdPersonWhiteMon;
    public Renderer[] teamRenderers;
    public TMP_Text overheadNameText;

    [Header("Оружие от третьего лица")]
    public GameObject[] remoteWeaponModels;

    [SyncVar(hook = nameof(OnWeaponSlotChanged))]
    public int syncedWeaponSlot = 2;

    private WeaponManager localWeaponManager;
    private int lastSentWeaponSlot = -1;

    [Header("Скрипты управления на корне Player")]
    public MonoBehaviour[] localScriptsOnRoot;

    [Header("Префабы декалей для сетевых попаданий")]
    public GameObject netImpactDecalPrefab;
    public GameObject netBloodHitPrefab;

    [Header("Отладка телепорта")]
    public bool debugTeleport = true;

    [SyncVar(hook = nameof(OnNicknameChanged))]
    public string syncedNickname = "Player";

    [SyncVar(hook = nameof(OnTeamChanged))]
    public int syncedTeam = 0;

    [SyncVar(hook = nameof(OnFlamerStateChanged))]
    public bool syncedFlamerFiring = false;

    [SyncVar]
    public float syncedLookPitch = 0f;

    [SyncVar]
    public bool syncedCrouch = false;

    [SyncVar]
    public int syncedMoveState = 0; // 0 = Idle, 1 = Walk, 2 = Run

    [SyncVar]
    public bool syncedIsRespawning = false;

    [HideInInspector] public string lastAttackerNick = "";
    [HideInInspector] public int lastAttackerTeam = -1;
    [HideInInspector] public string lastAttackerWeapon = "";
    [HideInInspector] public float lastAttackTime = -100f;

    private NetworkConnection serverLastAttackerConn;
    private string serverLastAttackerNick = "";
    private float serverLastDeathReportTime = -10f;

    private int localTeam = 0;
    private int lastSentMoveState = 0;
    private int appliedTeam = -1;
    private Vector3 baseModelScale = new Vector3(7f, 7f, 7f);
    private Vector3 lastFramePos;
    private Animation legacyAnim;
    private string clipIdle = "";
    private string clipWalk = "";
    private string clipRun = "";
    private RigidController localController;
    private Rigidbody cachedRb;
    private CharacterController cachedCharController;
    private Transform localCamTransform;
    private float lastSentPitch = 0f;
    private ParticleSystem remoteFlamePS;
    private bool lastSentFlamerState = false;
    private bool waitingTeleportAck = false;

    private bool isTeleportSnapActive = false;
    private Vector3 lockedTeleportPos;
    private Quaternion lockedTeleportRot;

    private struct InterpBackup
    {
        public Component comp;
        public FieldInfo posField;
        public FieldInfo rotField;
        public PropertyInfo posProp;
        public PropertyInfo rotProp;
        public bool origPos;
        public bool origRot;
    }

    private void Awake()
    {
        localController = GetComponent<RigidController>();
        cachedRb = GetComponent<Rigidbody>();
        cachedCharController = GetComponent<CharacterController>();
    }

    private void Start()
    {
        if (thirdPersonWhiteMon != null)
        {
            baseModelScale = thirdPersonWhiteMon.transform.localScale;
            legacyAnim = thirdPersonWhiteMon.GetComponentInChildren<Animation>(true);
            CacheAnimationClips();
        }
        if (localController == null) localController = GetComponent<RigidController>();
        if (cachedRb == null) cachedRb = GetComponent<Rigidbody>();
        if (cachedCharController == null) cachedCharController = GetComponent<CharacterController>();
        Camera cam = GetComponentInChildren<Camera>(true);
        if (cam != null) localCamTransform = cam.transform;
        lastFramePos = transform.position;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        int sceneHandle = gameObject.scene.handle;
        if (activeScoreSceneHandle != sceneHandle)
        {
            activeScoreSceneHandle = sceneHandle;
            blueKills = 0;
            redKills = 0;
            OnTeamScoresChanged?.Invoke(blueKills, redKills);
        }
    }

    public override void OnStopServer()
    {
        base.OnStopServer();
        blueKills = 0;
        redKills = 0;
        activeScoreSceneHandle = -1;
    }

    public override void OnStopClient()
    {
        base.OnStopClient();
        if (isLocalPlayer)
        {
            blueKills = 0;
            redKills = 0;
        }
    }

    public override void OnStartLocalPlayer()
    {
        if (localController == null) localController = GetComponent<RigidController>();
        if (cachedRb == null) cachedRb = GetComponent<Rigidbody>();
        if (cachedCharController == null) cachedCharController = GetComponent<CharacterController>();
        localWeaponManager = GetComponentInChildren<WeaponManager>(true);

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
        localTeam = savedTeam;
        CmdSetPlayerInfo(savedNick, savedTeam);

        StartCoroutine(TeleportToTeamSpawnRoutine(savedTeam));

        WeaponManager wm = GetComponentInChildren<WeaponManager>(true);
        if (wm != null)
        {
            wm.eqmt1 = true;
            wm.eqmt2 = true;
            wm.weaponToSelect = 2;
            wm.DeselectWeapon();
        }
    }

    public int GetEffectiveTeam()
    {
        return isLocalPlayer ? localTeam : syncedTeam;
    }

    public string GetActiveWeaponDisplayName()
    {
        if (localWeaponManager == null)
            localWeaponManager = GetComponentInChildren<WeaponManager>(true);

        if (localWeaponManager != null)
        {
            int slot = localWeaponManager.weaponToSelect;
            if (slot >= 0 && slot < WeaponSlotNames.Length)
                return WeaponSlotNames[slot];

            if (localWeaponManager.weaponsInUse != null &&
                slot >= 0 && slot < localWeaponManager.weaponsInUse.Length &&
                localWeaponManager.weaponsInUse[slot] != null)
            {
                return localWeaponManager.weaponsInUse[slot].name.ToUpperInvariant();
            }
        }

        return "WEAPON";
    }

    public void ClearLastAttacker()
    {
        lastAttackerNick = "";
        lastAttackerTeam = -1;
        lastAttackerWeapon = "";
        lastAttackTime = -100f;
    }

    [Command]
    public void CmdSetRespawning(bool respawning)
    {
        syncedIsRespawning = respawning;
    }

    private Transform FindTeamSpawn(int team)
    {
        string spawnName = (team == 1) ? "RedSpawn" : "BlueSpawn";
        GameObject spawnObj = GameObject.Find(spawnName);
        if (spawnObj != null) return spawnObj.transform;

        Transform[] allTransforms = Resources.FindObjectsOfTypeAll<Transform>();
        for (int i = 0; i < allTransforms.Length; i++)
        {
            Transform t = allTransforms[i];
            if (t == null || !t.gameObject.scene.IsValid()) continue;
            if (string.Equals(t.name.Trim(), spawnName, StringComparison.OrdinalIgnoreCase))
                return t;
        }

        return null;
    }

    private void ApplyLocalTransformAndPhysics(Vector3 pos, Quaternion rot)
    {
        transform.SetPositionAndRotation(pos, rot);

        if (cachedRb == null) cachedRb = GetComponent<Rigidbody>();
        if (cachedRb != null)
        {
            if (!cachedRb.isKinematic)
            {
                cachedRb.velocity = Vector3.zero;
                cachedRb.angularVelocity = Vector3.zero;
            }
            cachedRb.position = pos;
            cachedRb.rotation = rot;
        }

        Physics.SyncTransforms();
    }

    private void SetDontGoThroughThingsActive(bool active, Vector3 resetPos)
    {
        MonoBehaviour[] behaviours = GetComponentsInChildren<MonoBehaviour>(true);
        for (int i = 0; i < behaviours.Length; i++)
        {
            MonoBehaviour mb = behaviours[i];
            if (mb == null) continue;
            if (!mb.GetType().Name.Contains("DontGoThrough")) continue;

            if (!active)
            {
                mb.enabled = false;
            }
            else
            {
                FieldInfo[] fields = mb.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                for (int f = 0; f < fields.Length; f++)
                {
                    if (fields[f].FieldType != typeof(Vector3)) continue;
                    string fn = fields[f].Name.ToLower();
                    if (fn.Contains("prev") || fn.Contains("last"))
                        fields[f].SetValue(mb, resetPos);
                }
                mb.enabled = true;
            }
        }
    }

    private List<InterpBackup> DisableNetworkInterpolationTemporarily()
    {
        List<InterpBackup> backups = new List<InterpBackup>();
        NetworkBehaviour[] netBehaviours = GetComponentsInChildren<NetworkBehaviour>(true);
        for (int i = 0; i < netBehaviours.Length; i++)
        {
            NetworkBehaviour nb = netBehaviours[i];
            if (nb == null || nb == this) continue;

            Type t = nb.GetType();
            InterpBackup b = new InterpBackup { comp = nb };
            bool found = false;

            b.posField = t.GetField("interpolatePosition", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (b.posField != null && b.posField.FieldType == typeof(bool))
            {
                b.origPos = (bool)b.posField.GetValue(nb);
                b.posField.SetValue(nb, false);
                found = true;
            }
            else
            {
                b.posProp = t.GetProperty("interpolatePosition", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (b.posProp != null && b.posProp.PropertyType == typeof(bool) && b.posProp.CanRead && b.posProp.CanWrite)
                {
                    b.origPos = (bool)b.posProp.GetValue(nb);
                    b.posProp.SetValue(nb, false);
                    found = true;
                }
            }

            b.rotField = t.GetField("interpolateRotation", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (b.rotField != null && b.rotField.FieldType == typeof(bool))
            {
                b.origRot = (bool)b.rotField.GetValue(nb);
                b.rotField.SetValue(nb, false);
                found = true;
            }
            else
            {
                b.rotProp = t.GetProperty("interpolateRotation", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (b.rotProp != null && b.rotProp.PropertyType == typeof(bool) && b.rotProp.CanRead && b.rotProp.CanWrite)
                {
                    b.origRot = (bool)b.rotProp.GetValue(nb);
                    b.rotProp.SetValue(nb, false);
                    found = true;
                }
            }

            if (found) backups.Add(b);
        }
        return backups;
    }

    private void RestoreNetworkInterpolation(List<InterpBackup> backups)
    {
        if (backups == null) return;
        for (int i = 0; i < backups.Count; i++)
        {
            InterpBackup b = backups[i];
            if (b.comp == null) continue;
            if (b.posField != null) b.posField.SetValue(b.comp, b.origPos);
            else if (b.posProp != null) b.posProp.SetValue(b.comp, b.origPos);

            if (b.rotField != null) b.rotField.SetValue(b.comp, b.origRot);
            else if (b.rotProp != null) b.rotProp.SetValue(b.comp, b.origRot);
        }
    }

    private bool IsClientAuthorityNetworkBehaviour(NetworkBehaviour nb)
    {
        if (nb == null) return false;
        Type t = nb.GetType();

        FieldInfo syncDirField = t.GetField("syncDirection", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (syncDirField != null)
        {
            object val = syncDirField.GetValue(nb);
            return val != null && val.ToString() == "ClientToServer";
        }

        PropertyInfo syncDirProp = t.GetProperty("syncDirection", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (syncDirProp != null)
        {
            object val = syncDirProp.GetValue(nb);
            return val != null && val.ToString() == "ClientToServer";
        }

        FieldInfo clientAuthField = t.GetField("clientAuthority", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (clientAuthField != null && clientAuthField.FieldType == typeof(bool))
            return (bool)clientAuthField.GetValue(nb);

        return false;
    }

    private bool HasClientAuthorityTransformSync(out string foundSyncNames)
    {
        foundSyncNames = "";
        bool anyClientAuth = false;
        NetworkBehaviour[] netBehaviours = GetComponentsInChildren<NetworkBehaviour>(true);
        for (int i = 0; i < netBehaviours.Length; i++)
        {
            NetworkBehaviour nb = netBehaviours[i];
            if (nb == null || nb == this) continue;

            Type t = nb.GetType();
            bool hasTeleportMethod =
                t.GetMethod("CmdTeleport", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new[] { typeof(Vector3), typeof(Quaternion) }, null) != null ||
                t.GetMethod("CmdTeleport", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new[] { typeof(Vector3) }, null) != null;

            if (!hasTeleportMethod) continue;
            bool isCA = IsClientAuthorityNetworkBehaviour(nb);
            foundSyncNames += $"{t.Name}(ClientAuth={isCA}); ";
            if (isCA) anyClientAuth = true;
        }
        return anyClientAuth;
    }

    private bool InvokeSyncTeleportMethod(string methodName, Vector3 pos, Quaternion rot)
    {
        bool invoked = false;
        NetworkBehaviour[] netBehaviours = GetComponentsInChildren<NetworkBehaviour>(true);
        for (int i = 0; i < netBehaviours.Length; i++)
        {
            NetworkBehaviour nb = netBehaviours[i];
            if (nb == null || nb == this) continue;

            Type t = nb.GetType();
            MethodInfo mPosRot = t.GetMethod(
                methodName,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                new[] { typeof(Vector3), typeof(Quaternion) },
                null);
            if (mPosRot != null)
            {
                mPosRot.Invoke(nb, new object[] { pos, rot });
                invoked = true;
                continue;
            }

            MethodInfo mPos = t.GetMethod(
                methodName,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                new[] { typeof(Vector3) },
                null);
            if (mPos != null)
            {
                mPos.Invoke(nb, new object[] { pos });
                invoked = true;
            }
        }
        return invoked;
    }

    private IEnumerator PerformLockedTeleportRoutine(int team, Vector3 pos, Quaternion rot)
    {
        lockedTeleportPos = pos;
        lockedTeleportRot = rot;
        isTeleportSnapActive = true;

        List<InterpBackup> interpBackups = DisableNetworkInterpolationTemporarily();

        bool clientAuth = HasClientAuthorityTransformSync(out string syncInfo);
        bool cmdTeleportSent = false;

        ApplyLocalTransformAndPhysics(pos, rot);

        if (clientAuth)
            cmdTeleportSent = InvokeSyncTeleportMethod("CmdTeleport", pos, rot);

        waitingTeleportAck = true;
        if (clientAuth && cmdTeleportSent)
            CmdConfirmTeleport(pos, rot);
        else
            CmdRequestRespawnTeleport(team);

        float waitTimer = 0f;
        while (waitingTeleportAck && waitTimer < 0.8f)
        {
            ApplyLocalTransformAndPhysics(pos, rot);
            waitTimer += Time.unscaledDeltaTime;
            yield return null;
        }

        float settleTimer = 0f;
        while (settleTimer < 0.35f)
        {
            ApplyLocalTransformAndPhysics(pos, rot);
            settleTimer += Time.unscaledDeltaTime;
            yield return null;
        }

        for (int i = 0; i < 2; i++)
        {
            ApplyLocalTransformAndPhysics(pos, rot);
            yield return new WaitForFixedUpdate();
        }
        ApplyLocalTransformAndPhysics(pos, rot);

        RestoreNetworkInterpolation(interpBackups);
        isTeleportSnapActive = false;
    }

    private IEnumerator TeleportToTeamSpawnRoutine(int team)
    {
        if (localController == null) localController = GetComponent<RigidController>();
        if (cachedRb == null) cachedRb = GetComponent<Rigidbody>();
        if (cachedCharController == null) cachedCharController = GetComponent<CharacterController>();

        bool prevControllerEnabled = localController != null && localController.enabled;
        bool prevCharCtrlEnabled = cachedCharController != null && cachedCharController.enabled;
        if (localController != null) localController.enabled = false;
        if (cachedCharController != null) cachedCharController.enabled = false;
        SetDontGoThroughThingsActive(false, transform.position);

        RigidbodyInterpolation prevInterp = RigidbodyInterpolation.None;
        bool prevDetectCollisions = true;
        if (cachedRb != null)
        {
            prevInterp = cachedRb.interpolation;
            prevDetectCollisions = cachedRb.detectCollisions;
            if (!cachedRb.isKinematic)
            {
                cachedRb.velocity = Vector3.zero;
                cachedRb.angularVelocity = Vector3.zero;
            }
            cachedRb.detectCollisions = false;
            cachedRb.interpolation = RigidbodyInterpolation.None;
            cachedRb.isKinematic = true;
        }

        Transform spawnT = FindTeamSpawn(team);
        if (spawnT != null)
        {
            lockedTeleportPos = spawnT.position;
            lockedTeleportRot = spawnT.rotation;
            isTeleportSnapActive = true;
            ApplyLocalTransformAndPhysics(spawnT.position, spawnT.rotation);
        }

        yield return null;
        while (!NetworkClient.ready) yield return null;
        yield return new WaitForFixedUpdate();

        if (spawnT == null) spawnT = FindTeamSpawn(team);
        Vector3 finalPos = spawnT != null ? spawnT.position : transform.position;
        if (spawnT != null)
            yield return StartCoroutine(PerformLockedTeleportRoutine(team, spawnT.position, spawnT.rotation));
        else
            isTeleportSnapActive = false;

        if (cachedRb != null)
        {
            cachedRb.isKinematic = false;
            cachedRb.velocity = Vector3.zero;
            cachedRb.angularVelocity = Vector3.zero;
            cachedRb.detectCollisions = prevDetectCollisions;
            cachedRb.interpolation = prevInterp;
            cachedRb.WakeUp();
        }

        SetDontGoThroughThingsActive(true, finalPos);
        if (cachedCharController != null && prevCharCtrlEnabled)
            cachedCharController.enabled = true;
        if (localController != null && prevControllerEnabled)
            localController.enabled = true;
    }

    public IEnumerator RespawnTeleportRoutine(int team)
    {
        if (cachedRb == null) cachedRb = GetComponent<Rigidbody>();
        if (cachedCharController == null) cachedCharController = GetComponent<CharacterController>();

        bool prevCharCtrlEnabled = cachedCharController != null && cachedCharController.enabled;
        if (cachedCharController != null) cachedCharController.enabled = false;
        SetDontGoThroughThingsActive(false, transform.position);

        RigidbodyInterpolation prevInterp = cachedRb != null ? cachedRb.interpolation : RigidbodyInterpolation.None;
        bool prevDetectCollisions = cachedRb == null || cachedRb.detectCollisions;
        if (cachedRb != null)
        {
            if (!cachedRb.isKinematic)
            {
                cachedRb.velocity = Vector3.zero;
                cachedRb.angularVelocity = Vector3.zero;
            }
            cachedRb.detectCollisions = false;
            cachedRb.interpolation = RigidbodyInterpolation.None;
            cachedRb.isKinematic = true;
        }

        Transform spawnT = FindTeamSpawn(team);
        Vector3 finalPos = spawnT != null ? spawnT.position : transform.position;
        if (spawnT != null)
            yield return StartCoroutine(PerformLockedTeleportRoutine(team, spawnT.position, spawnT.rotation));

        if (cachedRb != null)
        {
            cachedRb.detectCollisions = prevDetectCollisions;
            cachedRb.interpolation = prevInterp;
        }

        SetDontGoThroughThingsActive(true, finalPos);
        if (cachedCharController != null && prevCharCtrlEnabled)
            cachedCharController.enabled = true;
    }

    private void LateUpdate()
    {
        if (isLocalPlayer && isTeleportSnapActive)
        {
            ApplyLocalTransformAndPhysics(lockedTeleportPos, lockedTeleportRot);
        }

        if (!isLocalPlayer && overheadNameText != null)
        {
            float targetNickY = syncedCrouch ? 0.72f : 1.8f;
            Vector3 nickLocalPos = overheadNameText.transform.localPosition;
            nickLocalPos.y = Mathf.MoveTowards(nickLocalPos.y, targetNickY, Time.deltaTime * 10f);
            overheadNameText.transform.localPosition = nickLocalPos;

            Camera cam = Camera.main;
            if (cam == null)
            {
                foreach (Camera c in Camera.allCameras)
                {
                    if (c != null && c.enabled && !c.name.ToLower().Contains("weapon") && !c.name.ToLower().Contains("ui"))
                    {
                        cam = c;
                        break;
                    }
                }
            }

            if (cam != null)
            {
                Vector3 camPos = cam.transform.position;
                Vector3 headTarget = transform.position + Vector3.up * (syncedCrouch ? 0.35f : 0.85f);
                Vector3 dir = headTarget - camPos;
                float dist = dir.magnitude;

                bool blocked = false;
                if (dist > 0.05f)
                {
                    RaycastHit[] hits = Physics.RaycastAll(camPos, dir.normalized, dist, ~0, QueryTriggerInteraction.Ignore);
                    for (int i = 0; i < hits.Length; i++)
                    {
                        Transform hRoot = hits[i].transform.root;
                        if (hRoot == transform.root || hRoot == cam.transform.root) continue;
                        blocked = true;
                        break;
                    }
                }

                bool shouldShow = !blocked && !syncedIsRespawning;
                if (overheadNameText.gameObject.activeSelf != shouldShow)
                    overheadNameText.gameObject.SetActive(shouldShow);

                if (shouldShow)
                    overheadNameText.transform.rotation = Quaternion.LookRotation(overheadNameText.transform.position - camPos);
            }
        }
    }

    [Command]
    private void CmdConfirmTeleport(Vector3 pos, Quaternion rot)
    {
        ApplyLocalTransformAndPhysics(pos, rot);

        if (isLocalPlayer)
            waitingTeleportAck = false;
        else if (connectionToClient != null)
            TargetConfirmTeleport(connectionToClient, pos, rot);
    }

    [Command]
    public void CmdRequestRespawnTeleport(int team)
    {
        Transform spawnT = FindTeamSpawn(team);
        if (spawnT == null)
        {
            if (isLocalPlayer) waitingTeleportAck = false;
            else if (connectionToClient != null) TargetConfirmTeleport(connectionToClient, transform.position, transform.rotation);
            return;
        }

        Vector3 pos = spawnT.position;
        Quaternion rot = spawnT.rotation;

        ApplyLocalTransformAndPhysics(pos, rot);
        InvokeSyncTeleportMethod("ServerTeleport", pos, rot);
        RpcAckTeleport(pos, rot);
    }

    [TargetRpc]
    private void TargetConfirmTeleport(NetworkConnection target, Vector3 pos, Quaternion rot)
    {
        waitingTeleportAck = false;
        ApplyLocalTransformAndPhysics(pos, rot);
    }

    [ClientRpc]
    private void RpcAckTeleport(Vector3 pos, Quaternion rot)
    {
        waitingTeleportAck = false;

        if (HasClientAuthorityTransformSync(out _) && isLocalPlayer)
            return;

        if (cachedRb == null) cachedRb = GetComponent<Rigidbody>();
        RigidbodyInterpolation prevInterp = cachedRb != null ? cachedRb.interpolation : RigidbodyInterpolation.None;
        bool wasKinematic = cachedRb != null && cachedRb.isKinematic;
        bool prevDetectCollisions = cachedRb == null || cachedRb.detectCollisions;

        if (cachedRb != null)
        {
            cachedRb.interpolation = RigidbodyInterpolation.None;
            cachedRb.detectCollisions = false;
            if (!wasKinematic)
            {
                cachedRb.velocity = Vector3.zero;
                cachedRb.angularVelocity = Vector3.zero;
                cachedRb.isKinematic = true;
            }
        }

        ApplyLocalTransformAndPhysics(pos, rot);

        if (cachedRb != null)
        {
            if (isLocalPlayer) cachedRb.isKinematic = wasKinematic;
            cachedRb.detectCollisions = prevDetectCollisions;
            cachedRb.interpolation = prevInterp;
        }
    }

    public override void OnStartClient()
    {
        if (isLocalPlayer) return;

        SetLayerAndTagRecursively(gameObject, 0, "Player");

        CapsuleCollider hitCap = GetComponent<CapsuleCollider>();
        if (hitCap == null)
        {
            hitCap = gameObject.AddComponent<CapsuleCollider>();
            hitCap.center = Vector3.zero;
            hitCap.radius = 0.6f;
            hitCap.height = 2.4f;
        }
        hitCap.enabled = true;
        hitCap.isTrigger = false;

        if (rootGO != null) rootGO.SetActive(false);
        if (thirdPersonWhiteMon != null)
        {
            thirdPersonWhiteMon.SetActive(true);
            legacyAnim = thirdPersonWhiteMon.GetComponentInChildren<Animation>(true);
            CacheAnimationClips();
        }
        if (overheadNameText != null) overheadNameText.gameObject.SetActive(true);

        if (localScriptsOnRoot != null)
        {
            for (int i = 0; i < localScriptsOnRoot.Length; i++)
                if (localScriptsOnRoot[i] != null) localScriptsOnRoot[i].enabled = false;
        }

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        ApplyVisuals(syncedNickname, syncedTeam);
        ApplyRemoteWeaponModel(syncedWeaponSlot);
        if (syncedFlamerFiring) UpdateRemoteFlamer(true);
    }

    private static void SetLayerAndTagRecursively(GameObject obj, int layer, string tag)
    {
        if (obj == null) return;
        obj.layer = layer;
        if (obj.CompareTag("Untagged")) obj.tag = tag;
        foreach (Transform child in obj.transform)
        {
            SetLayerAndTagRecursively(child.gameObject, layer, tag);
        }
    }

    private void Update()
    {
        if (isLocalPlayer)
        {
            if (localController != null && localController.IsCrouching != syncedCrouch)
            {
                syncedCrouch = localController.IsCrouching;
                CmdSetCrouch(syncedCrouch);
            }

            if (localWeaponManager == null)
                localWeaponManager = GetComponentInChildren<WeaponManager>(true);

            if (localWeaponManager != null)
            {
                int curSlot = localWeaponManager.weaponToSelect;
                if (curSlot != lastSentWeaponSlot)
                {
                    lastSentWeaponSlot = curSlot;
                    CmdSetWeaponSlot(curSlot);
                }
            }

            if (cachedRb == null) cachedRb = GetComponent<Rigidbody>();
            if (cachedRb != null)
            {
                Vector3 horizVel = cachedRb.velocity;
                horizVel.y = 0f;
                float spd = horizVel.magnitude;
                int curMoveState = spd > 0.35f
                    ? ((localController != null && localController.IsRunningState) ? 2 : 1)
                    : 0;
                if (curMoveState != lastSentMoveState)
                {
                    lastSentMoveState = curMoveState;
                    CmdSetMoveState(curMoveState);
                }
            }

            if (localCamTransform != null && syncedFlamerFiring)
            {
                float curPitch = localCamTransform.localEulerAngles.x;
                if (Mathf.Abs(Mathf.DeltaAngle(lastSentPitch, curPitch)) > 1.5f)
                {
                    lastSentPitch = curPitch;
                    CmdSetLookPitch(curPitch);
                }
            }
            return;
        }

        if (appliedTeam != syncedTeam)
        {
            appliedTeam = syncedTeam;
            ApplyVisuals(syncedNickname, syncedTeam);
        }

        if (thirdPersonWhiteMon != null)
        {
            float targetScaleY = syncedCrouch ? baseModelScale.y * 0.6f : baseModelScale.y;
            Vector3 curScale = thirdPersonWhiteMon.transform.localScale;
            curScale.y = Mathf.MoveTowards(curScale.y, targetScaleY, Time.deltaTime * 25f);
            thirdPersonWhiteMon.transform.localScale = curScale;
        }

        if (remoteFlamePS != null && syncedFlamerFiring)
        {
            remoteFlamePS.transform.localRotation = Quaternion.Euler(syncedLookPitch, 0f, 0f);
        }

        UpdateRemoteAnimations();
        lastFramePos = transform.position;
    }

    [Command]
    private void CmdSetWeaponSlot(int slot)
    {
        syncedWeaponSlot = slot;
    }

    private void OnWeaponSlotChanged(int oldSlot, int newSlot)
    {
        if (isLocalPlayer) return;
        ApplyRemoteWeaponModel(newSlot);
    }

    private void ApplyRemoteWeaponModel(int slot)
    {
        if (remoteWeaponModels == null) return;
        for (int i = 0; i < remoteWeaponModels.Length; i++)
        {
            if (remoteWeaponModels[i] != null)
                remoteWeaponModels[i].SetActive(i == slot);
        }
    }

    private void CacheAnimationClips()
    {
        if (legacyAnim == null) return;
        foreach (AnimationState state in legacyAnim)
        {
            if (state == null || state.clip == null) continue;
            string lower = state.name.ToLower();

            if (string.IsNullOrEmpty(clipIdle) && (lower.Contains("idle") || lower.Contains("stand")))
                clipIdle = state.name;
            else if (string.IsNullOrEmpty(clipWalk) && lower.Contains("walk"))
                clipWalk = state.name;
            else if (string.IsNullOrEmpty(clipRun) && lower.Contains("run"))
                clipRun = state.name;
        }

        if (string.IsNullOrEmpty(clipIdle) && legacyAnim.clip != null)
            clipIdle = legacyAnim.clip.name;
        if (string.IsNullOrEmpty(clipWalk))
            clipWalk = clipRun;
        if (string.IsNullOrEmpty(clipRun))
            clipRun = clipWalk;

        if (!string.IsNullOrEmpty(clipIdle) && legacyAnim[clipIdle] != null) legacyAnim[clipIdle].wrapMode = WrapMode.Loop;
        if (!string.IsNullOrEmpty(clipWalk) && legacyAnim[clipWalk] != null) legacyAnim[clipWalk].wrapMode = WrapMode.Loop;
        if (!string.IsNullOrEmpty(clipRun) && legacyAnim[clipRun] != null) legacyAnim[clipRun].wrapMode = WrapMode.Loop;
    }

    private void UpdateRemoteAnimations()
    {
        if (legacyAnim == null && thirdPersonWhiteMon != null)
            legacyAnim = thirdPersonWhiteMon.GetComponentInChildren<Animation>(true);
        if (legacyAnim == null) return;

        if (string.IsNullOrEmpty(clipIdle) && string.IsNullOrEmpty(clipWalk))
            CacheAnimationClips();

        string targetClip = clipIdle;
        float animSpeed = 1f;

        if (syncedMoveState == 2 && !string.IsNullOrEmpty(clipRun))
        {
            targetClip = clipRun;
            animSpeed = 1.15f;
        }
        else if (syncedMoveState == 1 && !string.IsNullOrEmpty(clipWalk))
        {
            targetClip = clipWalk;
            animSpeed = 1.1f;
        }

        if (!string.IsNullOrEmpty(targetClip) && legacyAnim[targetClip] != null)
        {
            legacyAnim[targetClip].speed = animSpeed;
            if (!legacyAnim.IsPlaying(targetClip))
                legacyAnim.CrossFade(targetClip, 0.12f);
        }
    }

    [Command]
    private void CmdSetPlayerInfo(string nick, int team)
    {
        syncedNickname = string.IsNullOrEmpty(nick) ? "Player" : nick;
        syncedTeam = team;

        if (connectionToClient != null)
            TargetSyncTeamScores(connectionToClient, blueKills, redKills);
    }

    [TargetRpc]
    private void TargetSyncTeamScores(NetworkConnection target, int currentBlueKills, int currentRedKills)
    {
        blueKills = currentBlueKills;
        redKills = currentRedKills;
        OnTeamScoresChanged?.Invoke(blueKills, redKills);
    }

    [Command]
    private void CmdSetCrouch(bool crouching)
    {
        syncedCrouch = crouching;
    }

    [Command]
    private void CmdSetMoveState(int moveState)
    {
        syncedMoveState = moveState;
    }

    [Command]
    private void CmdSetLookPitch(float pitch)
    {
        syncedLookPitch = pitch;
    }

    public void SetLocalFlamerActive(bool active)
    {
        if (!isLocalPlayer || lastSentFlamerState == active) return;
        lastSentFlamerState = active;
        CmdSetFlamerFiring(active);
    }

    [Command]
    private void CmdSetFlamerFiring(bool active)
    {
        syncedFlamerFiring = active;
    }

    private void OnFlamerStateChanged(bool oldVal, bool newVal)
    {
        if (isLocalPlayer) return;
        UpdateRemoteFlamer(newVal);
    }

    private void UpdateRemoteFlamer(bool active)
    {
        if (remoteFlamePS == null && thirdPersonWhiteMon != null)
        {
            GameObject flameGo = new GameObject("RemoteFlameFX");
            flameGo.transform.SetParent(thirdPersonWhiteMon.transform, false);
            flameGo.transform.localPosition = new Vector3(0.05f, 0.22f, 0.12f);
            flameGo.transform.localRotation = Quaternion.Euler(syncedLookPitch, 0f, 0f);

            remoteFlamePS = flameGo.AddComponent<ParticleSystem>();
            var main = remoteFlamePS.main;
            main.duration = 1f;
            main.loop = true;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.65f, 1.0f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(14f, 17f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.35f, 0.75f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = remoteFlamePS.emission;
            emission.enabled = false;
            emission.rateOverTime = 85f;

            var shape = remoteFlamePS.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 7f;
            shape.radius = 0.05f;

            ParticleSystemRenderer psr = remoteFlamePS.GetComponent<ParticleSystemRenderer>();
            if (psr != null)
            {
                Material mat = Resources.Load<Material>("FlamerFireMat");
                if (mat == null)
                {
                    Shader sh = Shader.Find("Legacy Shaders/Particles/Additive");
                    if (sh != null) mat = new Material(sh);
                }
                if (mat != null) psr.sharedMaterial = mat;
            }
        }

        if (remoteFlamePS != null)
        {
            remoteFlamePS.transform.localRotation = Quaternion.Euler(syncedLookPitch, 0f, 0f);
            var em = remoteFlamePS.emission;
            em.enabled = active;
            if (active && !remoteFlamePS.isPlaying) remoteFlamePS.Play(true);
        }
    }

    [Command]
    public void CmdSpawnSwordProjectile(int weaponSlot, Vector3 spawnPos, Vector3 dir, float speed)
    {
        RpcSpawnSwordProjectile(weaponSlot, spawnPos, dir, speed);
    }

    [ClientRpc]
    private void RpcSpawnSwordProjectile(int weaponSlot, Vector3 spawnPos, Vector3 dir, float speed)
    {
        if (isLocalPlayer) return;

        WeaponManager wm = GetComponentInChildren<WeaponManager>(true);
        if (wm == null || wm.weaponsInUse == null || weaponSlot < 0 || weaponSlot >= wm.weaponsInUse.Length)
            return;

        GameObject weaponObj = wm.weaponsInUse[weaponSlot];
        if (weaponObj == null) return;

        MeleeScriptFire meleeFire = weaponObj.GetComponentInChildren<MeleeScriptFire>(true);
        if (meleeFire == null || meleeFire.projectilePrefab == null) return;

        SpawnRemoteVisualProjectile(meleeFire.projectilePrefab, spawnPos, dir, speed);
    }

    [Command]
    public void CmdSpawnLauncherProjectile(int weaponSlot, Vector3 spawnPos, Vector3 dir, float speed)
    {
        RpcSpawnLauncherProjectile(weaponSlot, spawnPos, dir, speed);
    }

    [ClientRpc]
    private void RpcSpawnLauncherProjectile(int weaponSlot, Vector3 spawnPos, Vector3 dir, float speed)
    {
        if (isLocalPlayer) return;

        WeaponManager wm = GetComponentInChildren<WeaponManager>(true);
        if (wm == null || wm.weaponsInUse == null || weaponSlot < 0 || weaponSlot >= wm.weaponsInUse.Length)
            return;

        GameObject weaponObj = wm.weaponsInUse[weaponSlot];
        if (weaponObj == null) return;

        WeaponScriptNEW wepScript = weaponObj.GetComponentInChildren<WeaponScriptNEW>(true);
        if (wepScript == null || wepScript.projectilePrefab == null) return;

        SpawnRemoteVisualProjectile(wepScript.projectilePrefab, spawnPos, dir, speed);
    }

    private void SpawnRemoteVisualProjectile(Rigidbody prefab, Vector3 spawnPos, Vector3 dir, float speed)
    {
        if (prefab == null) return;

        Vector3 safeDir = dir.sqrMagnitude > 0.0001f ? dir.normalized : transform.forward;
        Rigidbody rb = Instantiate(prefab, spawnPos, Quaternion.LookRotation(safeDir));
        rb.velocity = safeDir * speed;

        Collider[] projCols = rb.GetComponentsInChildren<Collider>(true);
        Collider[] shooterCols = transform.root.GetComponentsInChildren<Collider>(true);
        for (int p = 0; p < projCols.Length; p++)
        {
            if (projCols[p] == null) continue;
            for (int s = 0; s < shooterCols.Length; s++)
            {
                if (shooterCols[s] == null) continue;
                Physics.IgnoreCollision(projCols[p], shooterCols[s]);
            }
        }

        DisableDamageOnRemoteProjectile(rb.gameObject);
    }

    private static void DisableDamageOnRemoteProjectile(GameObject projObj)
    {
        if (projObj == null) return;

        projObj.SendMessage("SetLocalOwner", false, SendMessageOptions.DontRequireReceiver);

        MonoBehaviour[] behaviours = projObj.GetComponentsInChildren<MonoBehaviour>(true);
        for (int i = 0; i < behaviours.Length; i++)
        {
            MonoBehaviour mb = behaviours[i];
            if (mb == null) continue;

            Type t = mb.GetType();
            FieldInfo[] fields = t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            for (int f = 0; f < fields.Length; f++)
            {
                FieldInfo field = fields[f];
                string fn = field.Name.ToLowerInvariant();

                if (field.FieldType == typeof(bool))
                {
                    if (fn == "islocalowner" || fn == "localowner" || fn == "candamage" || fn == "dealdamage" || fn == "applydamage")
                        field.SetValue(mb, false);
                }
                else if (fn.Contains("damage") || fn.Contains("dmg"))
                {
                    if (field.FieldType == typeof(float)) field.SetValue(mb, 0f);
                    else if (field.FieldType == typeof(int)) field.SetValue(mb, 0);
                }
            }

            PropertyInfo[] props = t.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            for (int p = 0; p < props.Length; p++)
            {
                PropertyInfo prop = props[p];
                if (!prop.CanWrite) continue;
                string pn = prop.Name.ToLowerInvariant();

                if (prop.PropertyType == typeof(bool))
                {
                    if (pn == "islocalowner" || pn == "localowner" || pn == "candamage" || pn == "dealdamage")
                        prop.SetValue(mb, false);
                }
                else if (pn.Contains("damage") || pn.Contains("dmg"))
                {
                    if (prop.PropertyType == typeof(float)) prop.SetValue(mb, 0f);
                    else if (prop.PropertyType == typeof(int)) prop.SetValue(mb, 0);
                }
            }
        }
    }

    [Command]
    public void CmdNotifyGunShot(Vector3 startPos, Vector3 endPos, Vector3 hitNormal, int hitType)
    {
        RpcPlayGunShot(startPos, endPos, hitNormal, hitType);
    }

    [ClientRpc]
    private void RpcPlayGunShot(Vector3 startPos, Vector3 endPos, Vector3 hitNormal, int hitType)
    {
        if (isLocalPlayer) return;

        TracerRunner.Spawn(startPos, endPos, 4f, 180f, 0.08f);

        Quaternion rot = hitNormal.sqrMagnitude > 0.01f ? Quaternion.FromToRotation(Vector3.up, hitNormal) : Quaternion.identity;
        Vector3 contact = endPos + hitNormal * 0.02f;

        if (hitType == 2 && netBloodHitPrefab != null)
        {
            GameObject b = Instantiate(netBloodHitPrefab, contact, rot);
            Destroy(b, 2f);
        }
        else if (hitType == 1 && netImpactDecalPrefab != null)
        {
            Instantiate(netImpactDecalPrefab, contact, rot);
        }
    }

    [Command]
    public void CmdDealDamageToTarget(uint targetNetId, int damage, string attackerNick, int attackerTeam, string weaponName)
    {
        if (damage <= 0) return;
        if (!NetworkServer.spawned.TryGetValue(targetNetId, out NetworkIdentity targetIdentity) || targetIdentity == null)
            return;

        NetworkPlayerSetup targetSetup = targetIdentity.GetComponent<NetworkPlayerSetup>();
        if (targetSetup == null || targetSetup == this || targetSetup.syncedIsRespawning) return;

        string safeNick = string.IsNullOrEmpty(attackerNick) ? syncedNickname : attackerNick;
        string safeWeapon = string.IsNullOrEmpty(weaponName) ? "WEAPON" : weaponName;

        targetSetup.serverLastAttackerConn = connectionToClient;
        targetSetup.serverLastAttackerNick = safeNick;

        targetSetup.RpcReceiveDamage(damage, safeNick, attackerTeam, safeWeapon);
    }

    [Command(requiresAuthority = false)]
    public void CmdDealDamageToThisPlayer(int damage, string attackerNick, int attackerTeam, string weaponName)
    {
        if (damage <= 0 || syncedIsRespawning) return;

        string safeNick = string.IsNullOrEmpty(attackerNick) ? "Player" : attackerNick;
        string safeWeapon = string.IsNullOrEmpty(weaponName) ? "WEAPON" : weaponName;
        RpcReceiveDamage(damage, safeNick, attackerTeam, safeWeapon);
    }

    [ClientRpc]
    private void RpcReceiveDamage(int damage, string attackerNick, int attackerTeam, string weaponName)
    {
        if (!isLocalPlayer) return;

        lastAttackerNick = string.IsNullOrEmpty(attackerNick) ? "Player" : attackerNick;
        lastAttackerTeam = attackerTeam;
        lastAttackerWeapon = string.IsNullOrEmpty(weaponName) ? "WEAPON" : weaponName;
        lastAttackTime = Time.time;

        PlayerDamageNew dmg = GetComponent<PlayerDamageNew>();
        if (dmg != null)
            dmg.PlayerDamage(damage);
    }

    [Command]
    public void CmdReportPlayerDeath(string killerNick, int killerTeam, string weaponName)
    {
        if (Time.time - serverLastDeathReportTime < 1.5f) return;
        serverLastDeathReportTime = Time.time;

        string safeKiller = string.IsNullOrEmpty(killerNick) ? "Player" : killerNick;
        string safeVictim = string.IsNullOrEmpty(syncedNickname) ? "Player" : syncedNickname;
        string safeWeapon = string.IsNullOrEmpty(weaponName) ? "WEAPON" : weaponName;

        bool isSelfKill = safeWeapon == "FALL" ||
                          (serverLastAttackerConn == connectionToClient && safeKiller == safeVictim && killerTeam == syncedTeam);

        if (!isSelfKill && killerTeam != syncedTeam)
        {
            if (killerTeam == 0) blueKills++;
            else if (killerTeam == 1) redKills++;
        }

        if (!isSelfKill && serverLastAttackerConn != null && serverLastAttackerConn != connectionToClient && serverLastAttackerNick == safeKiller)
        {
            TargetNotifyKillHitmarker(serverLastAttackerConn);
        }

        serverLastAttackerConn = null;
        serverLastAttackerNick = "";

        RpcBroadcastPlayerDeath(safeKiller, killerTeam, safeVictim, syncedTeam, safeWeapon, blueKills, redKills);
    }

    [TargetRpc]
    private void TargetNotifyKillHitmarker(NetworkConnection target)
    {
        GameHUDController.TriggerHitmarker(true);
    }

    [ClientRpc]
    private void RpcBroadcastPlayerDeath(string killerNick, int killerTeam, string victimNick, int victimTeam, string weaponName, int newBlueKills, int newRedKills)
    {
        blueKills = newBlueKills;
        redKills = newRedKills;
        OnTeamScoresChanged?.Invoke(blueKills, redKills);
        GameHUDController.AddKillFeedEntry(killerNick, killerTeam, victimNick, victimTeam, weaponName);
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
}