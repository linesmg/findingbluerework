using System.Collections;
using Mirror;
using TMPro;
using UnityEngine;

public class NetworkPlayerSetup : NetworkBehaviour
{
    [Header("Твоя иерархия Player")]
    public GameObject rootGO;
    public GameObject thirdPersonWhiteMon;
    public Renderer[] teamRenderers;
    public TMP_Text overheadNameText;

    [Header("Скрипты управления на корне Player")]
    public MonoBehaviour[] localScriptsOnRoot;

    [Header("Префабы декалей для сетевых попаданий")]
    public GameObject netImpactDecalPrefab;
    public GameObject netBloodHitPrefab;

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

    private int lastSentMoveState = 0;

    private int appliedTeam = -1;
    private Vector3 baseModelScale = new Vector3(7f, 7f, 7f);
    private Vector3 lastFramePos;
    private float smoothedSpeed = 0f;
    private Animation legacyAnim;
    private string clipIdle = "";
    private string clipWalk = "";
    private string clipRun = "";
    private RigidController localController;
    private Transform localCamTransform;
    private float lastSentPitch = 0f;
    private ParticleSystem remoteFlamePS;
    private bool lastSentFlamerState = false;

    private void Start()
    {
        if (thirdPersonWhiteMon != null)
        {
            baseModelScale = thirdPersonWhiteMon.transform.localScale;
            legacyAnim = thirdPersonWhiteMon.GetComponentInChildren<Animation>(true);
            CacheAnimationClips();
        }
        localController = GetComponent<RigidController>();
        Camera cam = GetComponentInChildren<Camera>(true);
        if (cam != null) localCamTransform = cam.transform;
        lastFramePos = transform.position;
    }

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

                gameObject.layer = 0;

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

        Rigidbody rb = GetComponent(typeof(Rigidbody)) as Rigidbody;
        if (rb != null) rb.isKinematic = true;

        ApplyVisuals(syncedNickname, syncedTeam);
        if (syncedFlamerFiring) UpdateRemoteFlamer(true);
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

            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 horizVel = rb.velocity;
                horizVel.y = 0f;
                float spd = horizVel.magnitude;
                int curMoveState = spd > 4.5f ? 2 : (spd > 0.35f ? 1 : 0);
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
        syncedNickname = nick;
        syncedTeam = team;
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
