// ============================================================
// MeleeScript.cs
// ============================================================
using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class MeleeScript : MonoBehaviour
{
    [Serializable]
    internal sealed class _0024MeleeAttack_0024613 : GenericGenerator<WaitForSeconds>
    {
        [Serializable]
        internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
        {
            internal MeleeScript _0024self__0024614;

            public _0024(MeleeScript self_) { _0024self__0024614 = self_; }

            public override bool MoveNext()
            {
                int num;
                switch (_state)
                {
                    default:
                        if (_0024self__0024614.inAttack) goto case 1;
                        _0024self__0024614.inAttack = true;

                        if (_0024self__0024614.axeHit != string.Empty && _0024self__0024614.weaponAnim != null)
                        {
                            Animation anim = _0024self__0024614.weaponAnim.GetComponent<Animation>();
                            if (anim != null && anim[_0024self__0024614.axeHit] != null)
                            {
                                anim[_0024self__0024614.axeHit].speed = anim[_0024self__0024614.axeHit].clip.length / _0024self__0024614.hitSpeed;
                                anim.Play(_0024self__0024614.axeHit);
                            }
                        }
                        num = (Yield(2, new WaitForSeconds(0.1f)) ? 1 : 0);
                        break;
                    case 2:
                        if (_0024self__0024614.stScript != null && _0024self__0024614.stScript.soundOn == 0)
                        {
                            AudioSource audio = _0024self__0024614.GetComponent<AudioSource>();
                            if (audio != null && _0024self__0024614.soundAxeSlash != null)
                            {
                                audio.clip = _0024self__0024614.soundAxeSlash;
                                audio.Play();
                            }
                        }
                        num = (Yield(3, new WaitForSeconds(0.1f)) ? 1 : 0);
                        break;
                    case 3:
                        _0024self__0024614.StartCoroutine(_0024self__0024614.MeleeAttackHit());
                        YieldDefault(1);
                        goto case 1;
                    case 1:
                        num = 0;
                        break;
                }
                return (byte)num != 0;
            }
        }

        internal MeleeScript _0024self__0024615;
        public _0024MeleeAttack_0024613(MeleeScript self_) { _0024self__0024615 = self_; }
        public override IEnumerator<WaitForSeconds> GetEnumerator() { return new _0024(_0024self__0024615); }
    }

    [Serializable]
    internal sealed class _0024MeleeAttackHit_0024616 : GenericGenerator<WaitForSeconds>
    {
        [Serializable]
        internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
        {
            internal Vector3 _0024direction_0024617;
            internal RaycastHit _0024hit_0024618;
            internal Vector3 _0024contact_0024619;
            internal Quaternion _0024rotation_0024620;
            internal GameObject _0024default1_0024621;
            internal GameObject _0024default2_0024622;
            internal MeleeScript _0024self__0024623;

            public _0024(MeleeScript self_) { _0024self__0024623 = self_; }

            public override bool MoveNext()
            {
                int state = _state;
                int num;
                if (state != 2)
                {
                    if (state != 1)
                    {
                                                Camera cam = Camera.main;
                        Vector3 rayPos = cam != null ? cam.transform.position : _0024self__0024623.transform.position;
                        _0024direction_0024617 = cam != null ? cam.transform.forward : _0024self__0024623.transform.TransformDirection(0f, 0f, 1f);
                        _0024hit_0024618 = default(RaycastHit);
                        int meleeMask = _0024self__0024623.layerMask.value | 1 | (1 << LayerMask.NameToLayer("TransparentFX"));
                        float reach = Mathf.Max(_0024self__0024623.meleeAttackRange, 3.8f);
                        if (Physics.SphereCast(rayPos, 0.35f, _0024direction_0024617, out _0024hit_0024618, reach, meleeMask))
                        {
                            _0024contact_0024619 = _0024hit_0024618.point;
                            _0024rotation_0024620 = Quaternion.FromToRotation(Vector3.up, _0024hit_0024618.normal);
                            if (_0024hit_0024618.distance <= reach)

                            {
                                if ((bool)_0024hit_0024618.rigidbody)
                                    _0024hit_0024618.rigidbody.AddForceAtPosition(_0024self__0024623.force * _0024direction_0024617, _0024hit_0024618.point);

                                if (_0024hit_0024618.transform.tag == "Untagged" || _0024hit_0024618.transform.tag == "Concrete" || _0024hit_0024618.transform.tag == "Dirt" || _0024hit_0024618.transform.tag == "Metal" || _0024hit_0024618.transform.tag == "canBeUsed" || _0024hit_0024618.transform.tag == "Vehicle")
                                {
                                    if (_0024self__0024623.meleeHitUntagged != null)
                                    {
                                        _0024default1_0024621 = UnityEngine.Object.Instantiate(_0024self__0024623.meleeHitUntagged, _0024contact_0024619, _0024rotation_0024620);
                                        _0024default1_0024621.transform.position = _0024hit_0024618.point;
                                        _0024default1_0024621.transform.localPosition = _0024default1_0024621.transform.localPosition + 0.02f * _0024hit_0024618.normal;
                                    }
                                    if (_0024self__0024623.stScript != null && _0024self__0024623.stScript.soundOn == 0)
                                    {
                                        AudioSource audio = _0024self__0024623.GetComponent<AudioSource>();
                                        if (audio != null && _0024self__0024623.meleeSlash != null)
                                        {
                                            audio.clip = _0024self__0024623.meleeSlash;
                                            audio.Play();
                                        }
                                    }
                                }
                                if (_0024hit_0024618.transform.tag == "Wood")
                                {
                                    if (_0024self__0024623.meleeHitWood != null)
                                    {
                                        _0024default2_0024622 = UnityEngine.Object.Instantiate(_0024self__0024623.meleeHitWood, _0024contact_0024619, _0024rotation_0024620);
                                        _0024default2_0024622.transform.position = _0024hit_0024618.point;
                                        _0024default2_0024622.transform.localPosition = _0024default2_0024622.transform.localPosition + 0.02f * _0024hit_0024618.normal;
                                    }
                                    if (_0024self__0024623.stScript != null && _0024self__0024623.stScript.soundOn == 0)
                                    {
                                        AudioSource audio = _0024self__0024623.GetComponent<AudioSource>();
                                        if (audio != null && _0024self__0024623.meleeSlash != null)
                                        {
                                            audio.clip = _0024self__0024623.meleeSlash;
                                            audio.Play();
                                        }
                                    }
                                }
                                if (_0024hit_0024618.transform.tag == "Enemy" && _0024self__0024623.meleeHitEnemy != null)
                                    UnityEngine.Object.Instantiate(_0024self__0024623.meleeHitEnemy, _0024contact_0024619, _0024rotation_0024620);

                                _0024hit_0024618.collider.SendMessageUpwards("ApplyDamage", _0024self__0024623.meleeDamage, SendMessageOptions.DontRequireReceiver);
                            }
                        }
                        num = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
                        goto IL_0402;
                    }
                }
                else
                {
                    _0024self__0024623.inAttack = false;
                    YieldDefault(1);
                }
                num = 0;
                goto IL_0402;
                IL_0402:
                return (byte)num != 0;
            }
        }

        internal MeleeScript _0024self__0024624;
        public _0024MeleeAttackHit_0024616(MeleeScript self_) { _0024self__0024624 = self_; }
        public override IEnumerator<WaitForSeconds> GetEnumerator() { return new _0024(_0024self__0024624); }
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
    public EZButtoncs mbt;
    public SaveTool stScript;

    public MeleeScript()
    {
        idleAnim = "Idle";
        meleeAttackRange = 3f;
        meleeDamage = 300f;
        axeHit = "HitAnim";
        DrawAnimation = "DrawAXE";
        force = 400f;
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
            // ---- УДАР ПО ЛКМ ----
            if (Input.GetMouseButtonDown(0))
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

    public virtual IEnumerator MeleeAttack() { return new _0024MeleeAttack_0024613(this).GetEnumerator(); }
    public virtual IEnumerator MeleeAttackHit() { return new _0024MeleeAttackHit_0024616(this).GetEnumerator(); }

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
        if (inAttack) inAttack = false;
        selected = false;
    }

    public virtual void Main() { }
}