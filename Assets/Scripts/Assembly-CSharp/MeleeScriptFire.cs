// ============================================================
// MeleeScriptFire.cs
// ============================================================
using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class MeleeScriptFire : MonoBehaviour
{
    [Serializable]
    internal sealed class _0024MeleeAttack_0024625 : GenericGenerator<WaitForSeconds>
    {
        [Serializable]
        internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
        {
            internal MeleeScriptFire _0024self__0024626;

            public _0024(MeleeScriptFire self_)
            {
                _0024self__0024626 = self_;
            }

            public override bool MoveNext()
            {
                int num;
                switch (_state)
                {
                    default:
                        if (_0024self__0024626.inAttack)
                        {
                            goto case 1;
                        }
                        _0024self__0024626.inAttack = true;
                        if (_0024self__0024626.axeHit != string.Empty && _0024self__0024626.weaponAnim != null)
                        {
                            Animation anim = _0024self__0024626.weaponAnim.GetComponent<Animation>();
                            if (anim != null && anim[_0024self__0024626.axeHit] != null)
                            {
                                anim[_0024self__0024626.axeHit].speed = anim[_0024self__0024626.axeHit].clip.length / _0024self__0024626.hitSpeed;
                                anim.Play(_0024self__0024626.axeHit);
                            }
                        }
                        num = (Yield(2, new WaitForSeconds(0.1f)) ? 1 : 0);
                        break;
                    case 2:
                        if (_0024self__0024626.stScript != null && _0024self__0024626.stScript.soundOn == 0)
                        {
                            AudioSource audio = _0024self__0024626.GetComponent<AudioSource>();
                            if (audio != null && _0024self__0024626.soundAxeSlash != null)
                            {
                                audio.clip = _0024self__0024626.soundAxeSlash;
                                audio.Play();
                            }
                        }
                        num = (Yield(3, new WaitForSeconds(0.1f)) ? 1 : 0);
                        break;
                    case 3:
                        _0024self__0024626.StartCoroutine(_0024self__0024626.MeleeAttackHit());
                        _0024self__0024626.fireProjectile();
                        YieldDefault(1);
                        goto case 1;
                    case 1:
                        num = 0;
                        break;
                }
                return (byte)num != 0;
            }
        }

        internal MeleeScriptFire _0024self__0024627;

        public _0024MeleeAttack_0024625(MeleeScriptFire self_)
        {
            _0024self__0024627 = self_;
        }

        public override IEnumerator<WaitForSeconds> GetEnumerator()
        {
            return new _0024(_0024self__0024627);
        }
    }

    [Serializable]
    internal sealed class _0024MeleeAttackHit_0024628 : GenericGenerator<WaitForSeconds>
    {
        [Serializable]
        internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
        {
            internal Vector3 _0024direction_0024629;
            internal RaycastHit _0024hit_0024630;
            internal Vector3 _0024contact_0024631;
            internal Quaternion _0024rotation_0024632;
            internal GameObject _0024default1_0024633;
            internal GameObject _0024default2_0024634;
            internal MeleeScriptFire _0024self__0024635;

            public _0024(MeleeScriptFire self_)
            {
                _0024self__0024635 = self_;
            }

            public override bool MoveNext()
            {
                int state = _state;
                int num;
                if (state != 2)
                {
                    if (state != 1)
                    {
                        _0024direction_0024629 = _0024self__0024635.transform.TransformDirection(0f, 0f, 1f);
                        _0024hit_0024630 = default(RaycastHit);
                        if (Physics.Raycast(_0024self__0024635.transform.position, _0024direction_0024629, out _0024hit_0024630, 1000f, _0024self__0024635.layerMask.value))
                        {
                            _0024contact_0024631 = _0024hit_0024630.point;
                            _0024rotation_0024632 = Quaternion.FromToRotation(Vector3.up, _0024hit_0024630.normal);
                            if (!(_0024hit_0024630.distance >= _0024self__0024635.meleeAttackRange))
                            {
                                if ((bool)_0024hit_0024630.rigidbody)
                                {
                                    _0024hit_0024630.rigidbody.AddForceAtPosition(_0024self__0024635.force * _0024direction_0024629, _0024hit_0024630.point);
                                }
                                if (_0024hit_0024630.transform.tag == "Untagged" || _0024hit_0024630.transform.tag == "Concrete" || _0024hit_0024630.transform.tag == "Dirt" || _0024hit_0024630.transform.tag == "Metal" || _0024hit_0024630.transform.tag == "canBeUsed" || _0024hit_0024630.transform.tag == "Vehicle")
                                {
                                    if (_0024self__0024635.meleeHitUntagged != null)
                                    {
                                        _0024default1_0024633 = UnityEngine.Object.Instantiate(_0024self__0024635.meleeHitUntagged, _0024contact_0024631, _0024rotation_0024632);
                                        _0024default1_0024633.transform.position = _0024hit_0024630.point;
                                        _0024default1_0024633.transform.localPosition = _0024default1_0024633.transform.localPosition + 0.02f * _0024hit_0024630.normal;
                                    }
                                    if (_0024self__0024635.stScript != null && _0024self__0024635.stScript.soundOn == 0)
                                    {
                                        AudioSource audio = _0024self__0024635.GetComponent<AudioSource>();
                                        if (audio != null && _0024self__0024635.meleeSlash != null)
                                        {
                                            audio.clip = _0024self__0024635.meleeSlash;
                                            audio.Play();
                                        }
                                    }
                                }
                                if (_0024hit_0024630.transform.tag == "Wood")
                                {
                                    if (_0024self__0024635.meleeHitWood != null)
                                    {
                                        _0024default2_0024634 = UnityEngine.Object.Instantiate(_0024self__0024635.meleeHitWood, _0024contact_0024631, _0024rotation_0024632);
                                        _0024default2_0024634.transform.position = _0024hit_0024630.point;
                                        _0024default2_0024634.transform.localPosition = _0024default2_0024634.transform.localPosition + 0.02f * _0024hit_0024630.normal;
                                    }
                                    if (_0024self__0024635.stScript != null && _0024self__0024635.stScript.soundOn == 0)
                                    {
                                        AudioSource audio = _0024self__0024635.GetComponent<AudioSource>();
                                        if (audio != null && _0024self__0024635.meleeSlash != null)
                                        {
                                            audio.clip = _0024self__0024635.meleeSlash;
                                            audio.Play();
                                        }
                                    }
                                }
                                if (_0024hit_0024630.transform.tag == "Enemy" && _0024self__0024635.meleeHitEnemy != null)
                                {
                                    UnityEngine.Object.Instantiate(_0024self__0024635.meleeHitEnemy, _0024contact_0024631, _0024rotation_0024632);
                                }
                                _0024hit_0024630.collider.SendMessageUpwards("ApplyDamage", _0024self__0024635.meleeDamage, SendMessageOptions.DontRequireReceiver);
                            }
                        }
                        num = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
                        goto IL_0402;
                    }
                }
                else
                {
                    _0024self__0024635.inAttack = false;
                    YieldDefault(1);
                }
                num = 0;
                goto IL_0402;
                IL_0402:
                return (byte)num != 0;
            }
        }

        internal MeleeScriptFire _0024self__0024636;

        public _0024MeleeAttackHit_0024628(MeleeScriptFire self_)
        {
            _0024self__0024636 = self_;
        }

        public override IEnumerator<WaitForSeconds> GetEnumerator()
        {
            return new _0024(_0024self__0024636);
        }
    }

    public float hitSpeed;
    public float drawSpeed;
    public GameObject weaponAnim;
    public string idleAnim;
    public float meleeAttackRange;
    public float meleeDamage;
    public AudioClip meleeSlash;
    public GameObject meleeHitUntagged;
    public GameObject meleeHitEnemy;
    public GameObject meleeHitWood;
    private bool inAttack;
    public string axeHit;
    public string DrawAnimation;
    public AudioClip soundDraw;
    public AudioClip soundAxeSlash;
    public Texture2D crosshair;
    public GUISkin mySkin;
    public float force;
    public bool selected;
    public LayerMask layerMask;
    public GameObject stObject;
    public GameObject launchPosition;
    public Rigidbody projectilePrefab;
    public float projectSpeed;
    private SaveTool stScript;
    public EZButtoncs mbt;

    public MeleeScriptFire()
    {
        idleAnim = "Idle";
        meleeAttackRange = 3f;
        meleeDamage = 300f;
        axeHit = "HitAnim";
        DrawAnimation = "DrawAXE";
        force = 400f;
        projectSpeed = 30f;
    }

    public virtual void Awake()
    {
        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();

        GameObject mbtObj = GameObject.Find("EZButtonController");
        if (mbtObj != null) mbt = mbtObj.GetComponent<EZButtoncs>();
    }

    public virtual void Start()
    {
        if (weaponAnim != null)
        {
            Animation anim = weaponAnim.GetComponent<Animation>();
            if (anim != null)
            {
                anim.wrapMode = WrapMode.Loop;
                if (anim[axeHit] != null)
                {
                    anim[axeHit].wrapMode = WrapMode.Once;
                    anim[axeHit].layer = 1;
                }
            }
        }
        inAttack = false;
    }

            public virtual void Update()
    {
        if (Time.timeScale <= 0f) return;
        if (selected)
        {
            bool fireDown = (MobileInputBridge.AllowMouseShoot && (Input.GetButtonDown("Fire1") || Input.GetMouseButtonDown(0))) || MobileInputBridge.FireDown;
            bool fireHeld = (MobileInputBridge.AllowMouseShoot && (Input.GetButton("Fire1") || Input.GetMouseButton(0))) || MobileInputBridge.FireHeld;

            if (fireDown || fireHeld)
            {
                StartCoroutine(MeleeAttack());
            }
            if (!inAttack && weaponAnim != null)
            {
                Animation anim = weaponAnim.GetComponent<Animation>();
                if (anim != null) anim.CrossFade(idleAnim);
            }
        }
    }



    // Старый прицел отключён – используется единый белый прицел в CombatCanvas
    public virtual void OnGUI()
    {
        // Прицел не рисуется
    }

    public virtual IEnumerator MeleeAttack()
    {
        return new _0024MeleeAttack_0024625(this).GetEnumerator();
    }

    public virtual IEnumerator MeleeAttackHit()
    {
        return new _0024MeleeAttackHit_0024628(this).GetEnumerator();
    }

    public virtual void DrawWeapon()
    {
        if (stScript != null && stScript.soundOn == 0)
        {
            AudioSource audio = GetComponent<AudioSource>();
            if (audio != null && soundDraw != null)
            {
                audio.clip = soundDraw;
                audio.Play();
            }
        }
        if (weaponAnim != null)
        {
            Animation anim = weaponAnim.GetComponent<Animation>();
            if (anim != null && anim[DrawAnimation] != null)
            {
                anim[DrawAnimation].speed = drawSpeed;
                anim.Play(DrawAnimation);
            }
        }
        selected = true;
    }

    public virtual void Deselect()
    {
        if (inAttack)
        {
            inAttack = false;
        }
        selected = false;
    }

        public virtual void fireProjectile()
    {
        if (projectilePrefab == null) return;
        Camera cam = Camera.main;
        if (cam == null)
        {
            foreach (Camera c in FindObjectsOfType<Camera>())
            {
                if (c != null && c.gameObject.activeInHierarchy && !c.name.Contains("Weapon") && !c.name.Contains("UI"))
                {
                    cam = c;
                    break;
                }
            }
        }

        Vector3 spawnPos = cam != null
            ? (cam.transform.position + cam.transform.forward * 0.85f - cam.transform.up * 0.1f)
            : (launchPosition != null ? launchPosition.transform.position : transform.position);

        Vector3 dir = cam != null ? cam.transform.forward : transform.forward;
        if (cam != null)
        {
            Ray aimRay = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(aimRay, out RaycastHit aimHit, 250f, layerMask.value))
            {
                dir = (aimHit.point - spawnPos).normalized;
            }
        }

        Rigidbody rigidbody = UnityEngine.Object.Instantiate(projectilePrefab, spawnPos, Quaternion.LookRotation(dir));
        rigidbody.velocity = dir * projectSpeed;

        GameObject playerObj = GameObject.Find("Player");
        if (playerObj != null)
        {
            Collider col1 = rigidbody.GetComponent<Collider>();
            Collider col2 = playerObj.transform.root.GetComponent<Collider>();
            if (col1 != null && col2 != null) Physics.IgnoreCollision(col1, col2);
        }
    }


    public virtual void Main()
    {
    }
}