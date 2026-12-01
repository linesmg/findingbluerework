using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class WeaponManager : MonoBehaviour
{
    [Serializable]
    internal sealed class _0024addStickGrenades_0024444 : GenericGenerator<WaitForSeconds>
    {
        [Serializable]
        internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
        {
            internal GrenadeScript _0024stickGrenade_0024445;
            internal WeaponManager _0024self__0024446;

            public _0024(WeaponManager self_) { _0024self__0024446 = self_; }

            public override bool MoveNext()
            {
                int state = _state;
                int num;
                if (state != 2)
                {
                    if (state != 1)
                    {
                        num = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
                        goto IL_0094;
                    }
                }
                else
                {
                    _0024stickGrenade_0024445 = (GrenadeScript)_0024self__0024446.weaponsInGame[8].gameObject.transform.GetComponent("GrenadeScript");
                    if (_0024stickGrenade_0024445 != null)
                        _0024self__0024446.StartCoroutine(_0024stickGrenade_0024445.DrawWeapon());
                    YieldDefault(1);
                }
                num = 0;
                goto IL_0094;
                IL_0094:
                return (byte)num != 0;
            }
        }

        internal WeaponManager _0024self__0024447;
        public _0024addStickGrenades_0024444(WeaponManager self_) { _0024self__0024447 = self_; }
        public override IEnumerator<WaitForSeconds> GetEnumerator() { return new _0024(_0024self__0024447); }
    }

    [Serializable]
    internal sealed class _0024Wait_0024448 : GenericGenerator<WaitForSeconds>
    {
        [Serializable]
        internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
        {
            internal WeaponManager _0024self__0024449;

            public _0024(WeaponManager self_) { _0024self__0024449 = self_; }

            public override bool MoveNext()
            {
                int num;
                switch (_state)
                {
                    default:
                        _0024self__0024449.canSwitch = false;
                        num = (Yield(2, new WaitForSeconds(_0024self__0024449.switchWeaponTime)) ? 1 : 0);
                        break;
                    case 2:
                        _0024self__0024449.SelectWeapon(_0024self__0024449.weaponToSelect);
                        num = (Yield(3, new WaitForSeconds(_0024self__0024449.switchWeaponTime)) ? 1 : 0);
                        break;
                    case 3:
                        _0024self__0024449.canSwitch = true;
                        YieldDefault(1);
                        goto case 1;
                    case 1:
                        num = 0;
                        break;
                }
                return (byte)num != 0;
            }
        }

        internal WeaponManager _0024self__0024450;
        public _0024Wait_0024448(WeaponManager self_) { _0024self__0024450 = self_; }
        public override IEnumerator<WaitForSeconds> GetEnumerator() { return new _0024(_0024self__0024450); }
    }

    public UIStateToggleBtn aimBtn;
    public GameObject[] weaponsInUse;
    public GameObject[] weaponsInGame;
    public Rigidbody[] worldModels;
    public RaycastHit hit;
    public float distance;
    public LayerMask layerMaskWeapon;
    public LayerMask layerMaskAmmo;
    public Transform dropPosition;
    public float switchWeaponTime;
    [HideInInspector] public bool canSwitch;
    [HideInInspector] public bool showWepGui;
    [HideInInspector] public bool showAmmoGui;
    private bool equipped;
    public int weaponToSelect;
    public int setElement;
    public int weaponToDrop;
    public GUISkin mySkin;
    public AudioClip pickupSound;
    private string textFromPickupScript;
    private string notes;
    private string note;
    private string note2;
    public bool eqmt1;
    public bool eqmt2;
    public bool eqmt3;
    public bool eqmt4;
    public bool eqmt5;
    public bool eqmt6;
    public bool eqmt7;
    public bool eqmt8;
    public bool eqmt9;
    public bool eqmt10;
    public SpriteText txtBullet;
    public SpriteText txtBullet2;
    public SpriteText txtBullet3;
    public SpriteText txtBullet4;
    public SpriteText txtBullet5;
    public SpriteText txtBullet6;
    public UIButton nolimitIcon;
    public UIButton iconPistol;
    public UIButton iconAK47;
    public UIButton iconShotgun;
    public UIButton iconSniper;
    public UIButton iconRPG;
    public UIButton iconGrenade;
    public UIButton iconFlamer;
    public UIButton iconFiresword;
    public UIButton iconIcesword;
    public UIButton iconLasersword;
    public itemStatus item;
    public EZButtoncs mbt;

    public WeaponManager()
    {
        distance = 2f;
        switchWeaponTime = 0.5f;
        canSwitch = true;
        textFromPickupScript = string.Empty;
        notes = string.Empty;
        note = "Press key <E> to pick up Ammo";
        note2 = "Select appropriate weapon to pick up ammo";
    }

    public virtual void Awake()
    {
        GameObject itemObj = GameObject.Find("02ItemStatus");
        if (itemObj != null) item = itemObj.GetComponent<itemStatus>();

        GameObject aimObj = GameObject.Find("EZButton1");
        if (aimObj != null) aimBtn = aimObj.GetComponent<UIStateToggleBtn>();

        GameObject mbtObj = GameObject.Find("EZButtonController");
        if (mbtObj != null) mbt = mbtObj.GetComponent<EZButtoncs>();
    }

    public virtual void Start()
    {
        if (item != null)
        {
            item.loadeqmt();
            if (item.weapon0 != 0) eqmt1 = true;
            if (item.weapon1 != 0) eqmt2 = true;
            if (item.weapon2 != 0) eqmt3 = true;
            if (item.weapon3 != 0) eqmt4 = true;
            if (item.weapon4 != 0) eqmt5 = true;
            if (item.weapon5 != 0) eqmt6 = true;
            if (item.weapon6 != 0) eqmt7 = true;
            if (item.weapon7 != 0) eqmt8 = true;
            if (item.weapon8 != 0) eqmt9 = true;
            if (item.weapon9 != 0) eqmt10 = true;
        }
        weaponToSelect = 0;
        DeselectWeapon();
    }

    public virtual void Update()
    {
        if (weaponToSelect == 1) { }

        int num = PressedNumberKey();
        if (num >= 0 && canSwitch)
        {
            int num2 = 0;
            for (int i = 0; i < Extensions.get_length(weaponsInUse); i++)
            {
                if (!OwnsSlot(i)) continue;
                if (num2 == num)
                {
                    if (i != weaponToSelect)
                    {
                        weaponToSelect = i;
                        DeselectWeapon();
                    }
                    break;
                }
                num2++;
            }
        }

        if (weaponToSelect == 0)
        {
            if (aimBtn != null) aimBtn.Hide(true);
            if (nolimitIcon != null) nolimitIcon.Hide(true);
            if (txtBullet != null) txtBullet.Hide(true);
            if (txtBullet2 != null) txtBullet2.Hide(true);
            if (txtBullet3 != null) txtBullet3.Hide(true);
            if (txtBullet4 != null) txtBullet4.Hide(true);
            if (txtBullet5 != null) txtBullet5.Hide(true);
            if (txtBullet6 != null) txtBullet6.Hide(true);
            if (iconPistol != null) iconPistol.Hide(true);
            if (iconAK47 != null) iconAK47.Hide(true);
            if (iconShotgun != null) iconShotgun.Hide(true);
            if (iconSniper != null) iconSniper.Hide(true);
            if (iconRPG != null) iconRPG.Hide(true);
            if (iconGrenade != null) iconGrenade.Hide(true);
            if (iconFlamer != null) iconFlamer.Hide(true);
            if (iconFiresword != null) iconFiresword.Hide(true);
            if (iconIcesword != null) iconIcesword.Hide(true);
            if (iconLasersword != null) iconLasersword.Hide(true);
        }
        if (weaponToSelect == 1 && eqmt1)
        {
            if (aimBtn != null) aimBtn.Hide(false);
            if (item != null && item.weapon0 == 1)
            {
                if (nolimitIcon != null) nolimitIcon.Hide(false);
                if (txtBullet != null) txtBullet.Hide(true);
            }
            else
            {
                if (nolimitIcon != null) nolimitIcon.Hide(true);
                if (txtBullet != null) txtBullet.Hide(false);
            }
            if (txtBullet2 != null) txtBullet2.Hide(true);
            if (txtBullet3 != null) txtBullet3.Hide(true);
            if (txtBullet4 != null) txtBullet4.Hide(true);
            if (txtBullet5 != null) txtBullet5.Hide(true);
            if (txtBullet6 != null) txtBullet6.Hide(true);
            if (iconPistol != null) iconPistol.Hide(false);
            if (iconAK47 != null) iconAK47.Hide(true);
            if (iconShotgun != null) iconShotgun.Hide(true);
            if (iconSniper != null) iconSniper.Hide(true);
            if (iconRPG != null) iconRPG.Hide(true);
            if (iconGrenade != null) iconGrenade.Hide(true);
            if (iconFlamer != null) iconFlamer.Hide(true);
            if (iconFiresword != null) iconFiresword.Hide(true);
            if (iconIcesword != null) iconIcesword.Hide(true);
            if (iconLasersword != null) iconLasersword.Hide(true);
        }
        if (weaponToSelect == 2 && eqmt2)
        {
            if (aimBtn != null) aimBtn.Hide(false);
            if (item != null && item.weapon1 == 1)
            {
                if (nolimitIcon != null) nolimitIcon.Hide(false);
                if (txtBullet2 != null) txtBullet2.Hide(true);
            }
            else
            {
                if (nolimitIcon != null) nolimitIcon.Hide(true);
                if (txtBullet2 != null) txtBullet2.Hide(false);
            }
            if (txtBullet != null) txtBullet.Hide(true);
            if (txtBullet3 != null) txtBullet3.Hide(true);
            if (txtBullet4 != null) txtBullet4.Hide(true);
            if (txtBullet5 != null) txtBullet5.Hide(true);
            if (txtBullet6 != null) txtBullet6.Hide(true);
            if (iconPistol != null) iconPistol.Hide(true);
            if (iconAK47 != null) iconAK47.Hide(false);
            if (iconShotgun != null) iconShotgun.Hide(true);
            if (iconSniper != null) iconSniper.Hide(true);
            if (iconRPG != null) iconRPG.Hide(true);
            if (iconGrenade != null) iconGrenade.Hide(true);
            if (iconFlamer != null) iconFlamer.Hide(true);
            if (iconFiresword != null) iconFiresword.Hide(true);
            if (iconIcesword != null) iconIcesword.Hide(true);
            if (iconLasersword != null) iconLasersword.Hide(true);
        }
        if (weaponToSelect == 3 && eqmt3)
        {
            if (aimBtn != null) aimBtn.Hide(false);
            if (item != null && item.weapon2 == 1)
            {
                if (nolimitIcon != null) nolimitIcon.Hide(false);
                if (txtBullet3 != null) txtBullet3.Hide(true);
            }
            else
            {
                if (nolimitIcon != null) nolimitIcon.Hide(true);
                if (txtBullet3 != null) txtBullet3.Hide(false);
            }
            if (txtBullet != null) txtBullet.Hide(true);
            if (txtBullet2 != null) txtBullet2.Hide(true);
            if (txtBullet4 != null) txtBullet4.Hide(true);
            if (txtBullet5 != null) txtBullet5.Hide(true);
            if (txtBullet6 != null) txtBullet6.Hide(true);
            if (iconPistol != null) iconPistol.Hide(true);
            if (iconAK47 != null) iconAK47.Hide(true);
            if (iconShotgun != null) iconShotgun.Hide(false);
            if (iconSniper != null) iconSniper.Hide(true);
            if (iconRPG != null) iconRPG.Hide(true);
            if (iconGrenade != null) iconGrenade.Hide(true);
            if (iconFlamer != null) iconFlamer.Hide(true);
            if (iconFiresword != null) iconFiresword.Hide(true);
            if (iconIcesword != null) iconIcesword.Hide(true);
            if (iconLasersword != null) iconLasersword.Hide(true);
        }
        if (weaponToSelect == 4 && eqmt4)
        {
            if (aimBtn != null) aimBtn.Hide(false);
            if (item != null && item.weapon3 == 1)
            {
                if (nolimitIcon != null) nolimitIcon.Hide(false);
                if (txtBullet4 != null) txtBullet4.Hide(true);
            }
            else
            {
                if (nolimitIcon != null) nolimitIcon.Hide(true);
                if (txtBullet4 != null) txtBullet4.Hide(false);
            }
            if (txtBullet != null) txtBullet.Hide(true);
            if (txtBullet2 != null) txtBullet2.Hide(true);
            if (txtBullet3 != null) txtBullet3.Hide(true);
            if (txtBullet5 != null) txtBullet5.Hide(true);
            if (txtBullet6 != null) txtBullet6.Hide(true);
            if (iconPistol != null) iconPistol.Hide(true);
            if (iconAK47 != null) iconAK47.Hide(true);
            if (iconShotgun != null) iconShotgun.Hide(true);
            if (iconSniper != null) iconSniper.Hide(false);
            if (iconRPG != null) iconRPG.Hide(true);
            if (iconGrenade != null) iconGrenade.Hide(true);
            if (iconFlamer != null) iconFlamer.Hide(true);
            if (iconFiresword != null) iconFiresword.Hide(true);
            if (iconIcesword != null) iconIcesword.Hide(true);
            if (iconLasersword != null) iconLasersword.Hide(true);
        }
        if (weaponToSelect == 5 && eqmt5)
        {
            if (aimBtn != null) aimBtn.Hide(false);
            if (item != null && item.weapon4 == 1)
            {
                if (nolimitIcon != null) nolimitIcon.Hide(false);
                if (txtBullet5 != null) txtBullet5.Hide(true);
            }
            else
            {
                if (nolimitIcon != null) nolimitIcon.Hide(true);
                if (txtBullet5 != null) txtBullet5.Hide(false);
            }
            if (txtBullet != null) txtBullet.Hide(true);
            if (txtBullet2 != null) txtBullet2.Hide(true);
            if (txtBullet3 != null) txtBullet3.Hide(true);
            if (txtBullet4 != null) txtBullet4.Hide(true);
            if (txtBullet6 != null) txtBullet6.Hide(true);
            if (iconPistol != null) iconPistol.Hide(true);
            if (iconAK47 != null) iconAK47.Hide(true);
            if (iconShotgun != null) iconShotgun.Hide(true);
            if (iconSniper != null) iconSniper.Hide(true);
            if (iconRPG != null) iconRPG.Hide(false);
            if (iconGrenade != null) iconGrenade.Hide(true);
            if (iconFlamer != null) iconFlamer.Hide(true);
            if (iconFiresword != null) iconFiresword.Hide(true);
            if (iconIcesword != null) iconIcesword.Hide(true);
            if (iconLasersword != null) iconLasersword.Hide(true);
        }
        if (weaponToSelect == 6 && eqmt6)
        {
            if (aimBtn != null) aimBtn.Hide(true);
            if (item != null && item.weapon5 == 1)
            {
                if (nolimitIcon != null) nolimitIcon.Hide(false);
                if (txtBullet6 != null) txtBullet6.Hide(true);
            }
            else
            {
                if (nolimitIcon != null) nolimitIcon.Hide(true);
                if (txtBullet6 != null) txtBullet6.Hide(false);
            }
            if (txtBullet != null) txtBullet.Hide(true);
            if (txtBullet2 != null) txtBullet2.Hide(true);
            if (txtBullet3 != null) txtBullet3.Hide(true);
            if (txtBullet4 != null) txtBullet4.Hide(true);
            if (txtBullet5 != null) txtBullet5.Hide(true);
            if (iconPistol != null) iconPistol.Hide(true);
            if (iconAK47 != null) iconAK47.Hide(true);
            if (iconShotgun != null) iconShotgun.Hide(true);
            if (iconSniper != null) iconSniper.Hide(true);
            if (iconRPG != null) iconRPG.Hide(true);
            if (iconGrenade != null) iconGrenade.Hide(false);
            if (iconFlamer != null) iconFlamer.Hide(true);
            if (iconFiresword != null) iconFiresword.Hide(true);
            if (iconIcesword != null) iconIcesword.Hide(true);
            if (iconLasersword != null) iconLasersword.Hide(true);
        }
        if (weaponToSelect == 7 && eqmt7)
        {
            if (aimBtn != null) aimBtn.Hide(false);
            if (nolimitIcon != null) nolimitIcon.Hide(false);
            if (txtBullet != null) txtBullet.Hide(true);
            if (txtBullet2 != null) txtBullet2.Hide(true);
            if (txtBullet3 != null) txtBullet3.Hide(true);
            if (txtBullet4 != null) txtBullet4.Hide(true);
            if (txtBullet5 != null) txtBullet5.Hide(true);
            if (txtBullet6 != null) txtBullet6.Hide(true);
            if (iconPistol != null) iconPistol.Hide(true);
            if (iconAK47 != null) iconAK47.Hide(true);
            if (iconShotgun != null) iconShotgun.Hide(true);
            if (iconSniper != null) iconSniper.Hide(true);
            if (iconRPG != null) iconRPG.Hide(true);
            if (iconGrenade != null) iconGrenade.Hide(true);
            if (iconFlamer != null) iconFlamer.Hide(false);
            if (iconFiresword != null) iconFiresword.Hide(true);
            if (iconIcesword != null) iconIcesword.Hide(true);
            if (iconLasersword != null) iconLasersword.Hide(true);
        }
        if (weaponToSelect == 8 && eqmt8)
        {
            if (aimBtn != null) aimBtn.Hide(true);
            if (nolimitIcon != null) nolimitIcon.Hide(false);
            if (txtBullet != null) txtBullet.Hide(true);
            if (txtBullet2 != null) txtBullet2.Hide(true);
            if (txtBullet3 != null) txtBullet3.Hide(true);
            if (txtBullet4 != null) txtBullet4.Hide(true);
            if (txtBullet5 != null) txtBullet5.Hide(true);
            if (txtBullet6 != null) txtBullet6.Hide(true);
            if (iconPistol != null) iconPistol.Hide(true);
            if (iconAK47 != null) iconAK47.Hide(true);
            if (iconShotgun != null) iconShotgun.Hide(true);
            if (iconSniper != null) iconSniper.Hide(true);
            if (iconRPG != null) iconRPG.Hide(true);
            if (iconGrenade != null) iconGrenade.Hide(true);
            if (iconFlamer != null) iconFlamer.Hide(true);
            if (iconFiresword != null) iconFiresword.Hide(false);
            if (iconIcesword != null) iconIcesword.Hide(true);
            if (iconLasersword != null) iconLasersword.Hide(true);
        }
        if (weaponToSelect == 9 && eqmt9)
        {
            if (aimBtn != null) aimBtn.Hide(true);
            if (nolimitIcon != null) nolimitIcon.Hide(false);
            if (txtBullet != null) txtBullet.Hide(true);
            if (txtBullet2 != null) txtBullet2.Hide(true);
            if (txtBullet3 != null) txtBullet3.Hide(true);
            if (txtBullet4 != null) txtBullet4.Hide(true);
            if (txtBullet5 != null) txtBullet5.Hide(true);
            if (txtBullet6 != null) txtBullet6.Hide(true);
            if (iconPistol != null) iconPistol.Hide(true);
            if (iconAK47 != null) iconAK47.Hide(true);
            if (iconShotgun != null) iconShotgun.Hide(true);
            if (iconSniper != null) iconSniper.Hide(true);
            if (iconRPG != null) iconRPG.Hide(true);
            if (iconGrenade != null) iconGrenade.Hide(true);
            if (iconFlamer != null) iconFlamer.Hide(true);
            if (iconFiresword != null) iconFiresword.Hide(true);
            if (iconIcesword != null) iconIcesword.Hide(false);
            if (iconLasersword != null) iconLasersword.Hide(true);
        }
        if (weaponToSelect == 10 && eqmt10)
        {
            if (aimBtn != null) aimBtn.Hide(true);
            if (nolimitIcon != null) nolimitIcon.Hide(false);
            if (txtBullet != null) txtBullet.Hide(true);
            if (txtBullet2 != null) txtBullet2.Hide(true);
            if (txtBullet3 != null) txtBullet3.Hide(true);
            if (txtBullet4 != null) txtBullet4.Hide(true);
            if (txtBullet5 != null) txtBullet5.Hide(true);
            if (txtBullet6 != null) txtBullet6.Hide(true);
            if (iconPistol != null) iconPistol.Hide(true);
            if (iconAK47 != null) iconAK47.Hide(true);
            if (iconShotgun != null) iconShotgun.Hide(true);
            if (iconSniper != null) iconSniper.Hide(true);
            if (iconRPG != null) iconRPG.Hide(true);
            if (iconGrenade != null) iconGrenade.Hide(true);
            if (iconFlamer != null) iconFlamer.Hide(true);
            if (iconFiresword != null) iconFiresword.Hide(true);
            if (iconIcesword != null) iconIcesword.Hide(true);
            if (iconLasersword != null) iconLasersword.Hide(false);
        }

        if (mbt != null && mbt.btpress4 && canSwitch)
        {
            weaponToSelect++;
            if (weaponToSelect == 1 && !eqmt1) weaponToSelect++;
            if (weaponToSelect == 2 && !eqmt2) weaponToSelect++;
            if (weaponToSelect == 3 && !eqmt3) weaponToSelect++;
            if (weaponToSelect == 4 && !eqmt4) weaponToSelect++;
            if (weaponToSelect == 5 && !eqmt5) weaponToSelect++;
            if (weaponToSelect == 6 && !eqmt6) weaponToSelect++;
            if (weaponToSelect == 7 && !eqmt7) weaponToSelect++;
            if (weaponToSelect == 8 && !eqmt8) weaponToSelect++;
            if (weaponToSelect == 9 && !eqmt9) weaponToSelect++;
            if (weaponToSelect == 10 && !eqmt10) weaponToSelect++;
            if (weaponToSelect > Extensions.get_length(weaponsInUse) - 1) weaponToSelect = 0;
            DeselectWeapon();
        }

        Vector3 position = base.transform.parent.position;
        Vector3 direction = base.transform.TransformDirection(Vector3.forward);
        
        if (Physics.Raycast(position, direction, out hit, distance, layerMaskWeapon.value))
        {
            WeaponIndex weaponIndex = (WeaponIndex)hit.transform.GetComponent("WeaponIndex");
            if (weaponIndex != null)
            {
                setElement = weaponIndex.setWeapon;
                showWepGui = true;
                if (weaponsInUse[0] != weaponsInGame[setElement] && weaponsInUse[1] != weaponsInGame[setElement])
                    equipped = false;
                else
                    equipped = true;

                if (canSwitch)
                {
                    if (!equipped && Input.GetKeyDown("e"))
                    {
                        DropWeapon(weaponToDrop);
                        DeselectWeapon();
                        weaponsInUse[weaponToSelect] = weaponsInGame[setElement];
                        if (setElement == 8)
                        {
                            Pickup pickup = (Pickup)hit.transform.GetComponent("Pickup");
                            if (pickup != null) StartCoroutine(addStickGrenades(pickup.amount));
                        }
                        if (hit.collider != null && hit.collider.transform.parent != null)
                            UnityEngine.Object.Destroy(hit.collider.transform.parent.gameObject);
                    }
                    else if (setElement == 8 && Input.GetKeyDown("e"))
                    {
                        Pickup pickup2 = (Pickup)hit.transform.GetComponent("Pickup");
                        if (pickup2 != null) StartCoroutine(addStickGrenades(pickup2.amount));
                        if (hit.collider != null && hit.collider.transform.parent != null)
                            UnityEngine.Object.Destroy(hit.collider.transform.parent.gameObject);
                    }
                }
            }
        }
        else showWepGui = false;

        if (Physics.Raycast(position, direction, out hit, distance, layerMaskAmmo.value))
        {
            showAmmoGui = true;
            if (!hit.transform.CompareTag("Ammo")) return;
            Pickup pickup3 = (Pickup)hit.transform.GetComponent("Pickup");
            if (pickup3 == null) return;

            if (pickup3.pickupType == PickupType.Magazines)
            {
                WeaponScriptNEW weaponScriptNEW = (WeaponScriptNEW)weaponsInUse[weaponToSelect].gameObject.transform.GetComponent("WeaponScriptNEW");
                if (weaponScriptNEW != null && weaponScriptNEW.firstMode != fireMode.launcher)
                {
                    notes = string.Empty;
                    textFromPickupScript = note;
                    if (Input.GetKeyDown("e"))
                    {
                        if (weaponScriptNEW.ammoMode == Ammo.Magazines)
                            weaponScriptNEW.magazines += pickup3.amount;
                        else
                            weaponScriptNEW.magazines += pickup3.amount * weaponScriptNEW.bulletsPerMag;

                        GetComponent<AudioSource>().clip = pickupSound;
                        GetComponent<AudioSource>().Play();
                        UnityEngine.Object.Destroy(hit.collider.gameObject);
                    }
                }
                else
                {
                    textFromPickupScript = pickup3.AmmoInfo;
                    notes = note2;
                }
            }

            if (pickup3.pickupType == PickupType.SniperMagazines)
            {
                SniperScript sniperScript = (SniperScript)weaponsInUse[weaponToSelect].gameObject.transform.GetComponent("SniperScript");
                if (sniperScript != null)
                {
                    notes = string.Empty;
                    textFromPickupScript = note;
                    if (Input.GetKeyDown("e"))
                    {
                        sniperScript.magazines += pickup3.amount;
                        GetComponent<AudioSource>().clip = pickupSound;
                        GetComponent<AudioSource>().Play();
                        UnityEngine.Object.Destroy(hit.collider.gameObject);
                    }
                }
                else
                {
                    textFromPickupScript = pickup3.AmmoInfo;
                    notes = note2;
                }
            }

            if (pickup3.pickupType == PickupType.Projectiles)
            {
                WeaponScriptNEW weaponScriptNEW2 = (WeaponScriptNEW)weaponsInUse[weaponToSelect].gameObject.transform.GetComponent("WeaponScriptNEW");
                if (weaponScriptNEW2 != null && weaponScriptNEW2.secondMode == fireMode.launcher)
                {
                    notes = string.Empty;
                    textFromPickupScript = note;
                    if (Input.GetKeyDown("e"))
                    {
                        GetComponent<AudioSource>().clip = pickupSound;
                        GetComponent<AudioSource>().Play();
                        UnityEngine.Object.Destroy(hit.collider.gameObject);
                    }
                }
                else
                {
                    textFromPickupScript = pickup3.AmmoInfo;
                    notes = note2;
                }
            }

            if (pickup3.pickupType == PickupType.Rockets)
            {
                WeaponScriptNEW weaponScriptNEW3 = (WeaponScriptNEW)weaponsInUse[weaponToSelect].gameObject.transform.GetComponent("WeaponScriptNEW");
                if (weaponScriptNEW3 != null && weaponScriptNEW3.firstMode == fireMode.launcher)
                {
                    notes = string.Empty;
                    textFromPickupScript = note;
                    if (Input.GetKeyDown("e"))
                    {
                        weaponScriptNEW3.EnableProjectileRenderer();
                        GetComponent<AudioSource>().clip = pickupSound;
                        GetComponent<AudioSource>().Play();
                        UnityEngine.Object.Destroy(hit.collider.gameObject);
                    }
                }
                else
                {
                    textFromPickupScript = pickup3.AmmoInfo;
                    notes = note2;
                }
            }

            if (pickup3.pickupType == PickupType.Shells)
            {
                ShotGunScriptNEW shotGunScriptNEW = (ShotGunScriptNEW)weaponsInUse[weaponToSelect].gameObject.transform.GetComponent("ShotGunScriptNEW");
                if (shotGunScriptNEW != null)
                {
                    notes = string.Empty;
                    textFromPickupScript = note;
                    if (Input.GetKeyDown("e"))
                    {
                        shotGunScriptNEW.magazines += pickup3.amount;
                        GetComponent<AudioSource>().clip = pickupSound;
                        GetComponent<AudioSource>().Play();
                        UnityEngine.Object.Destroy(hit.collider.gameObject);
                    }
                }
                else
                {
                    textFromPickupScript = pickup3.AmmoInfo;
                    notes = note2;
                }
            }

            if (pickup3.pickupType == PickupType.Health)
            {
                textFromPickupScript = pickup3.AmmoInfo;
                notes = string.Empty;
                if (Input.GetKeyDown("e"))
                {
                    GameObject gameObject = GameObject.Find("Player");
                    if (gameObject != null)
                    {
                        PlayerDamageNew playerDamageNew = (PlayerDamageNew)gameObject.gameObject.transform.GetComponent("PlayerDamageNew");
                        if (playerDamageNew != null)
                            playerDamageNew.hitPoints += pickup3.amount;
                    }
                    GetComponent<AudioSource>().clip = pickupSound;
                    GetComponent<AudioSource>().Play();
                    UnityEngine.Object.Destroy(hit.collider.gameObject);
                }
            }
        }
        else showAmmoGui = false;
    }

    public virtual void HideAll()
    {
        if (nolimitIcon != null) nolimitIcon.Hide(true);
        if (txtBullet != null) txtBullet.Hide(true);
        if (txtBullet2 != null) txtBullet2.Hide(true);
        if (txtBullet3 != null) txtBullet3.Hide(true);
        if (txtBullet4 != null) txtBullet4.Hide(true);
        if (txtBullet5 != null) txtBullet5.Hide(true);
        if (txtBullet6 != null) txtBullet6.Hide(true);
        if (iconPistol != null) iconPistol.Hide(true);
        if (iconAK47 != null) iconAK47.Hide(true);
        if (iconShotgun != null) iconShotgun.Hide(true);
        if (iconSniper != null) iconSniper.Hide(true);
        if (iconRPG != null) iconRPG.Hide(true);
        if (iconGrenade != null) iconGrenade.Hide(true);
        if (iconFlamer != null) iconFlamer.Hide(true);
        if (iconFiresword != null) iconFiresword.Hide(true);
        if (iconIcesword != null) iconIcesword.Hide(true);
        if (iconLasersword != null) iconLasersword.Hide(true);
    }

    public virtual IEnumerator addStickGrenades(int amount)
    {
        return new _0024addStickGrenades_0024444(this).GetEnumerator();
    }

    public virtual void OnGUI()
    {
        GUI.skin = mySkin;
        GUIStyle style = mySkin.customStyles[0];
        if (showWepGui)
        {
            if (!equipped)
            {
                GUI.Label(new Rect(Screen.width - Screen.width / 1.7f, Screen.height - Screen.height / 1.4f, 800f, 100f), "Press key << E >> to pickup weapon", style);
            }
            else
            {
                GUI.Label(new Rect(Screen.width - Screen.width / 1.7f, Screen.height - Screen.height / 1.4f, 800f, 100f), "Weapon is already equipped");
            }
        }
        if (showAmmoGui)
        {
            GUI.Label(new Rect(Screen.width - Screen.width / 1.7f, Screen.height - Screen.height / 1.4f, 800f, 200f), notes + "\n" + textFromPickupScript, style);
        }
    }

    private bool OwnsSlot(int slot)
    {
        switch (slot)
        {
            case 0: return true;
            case 1: return eqmt1;
            case 2: return eqmt2;
            case 3: return eqmt3;
            case 4: return eqmt4;
            case 5: return eqmt5;
            case 6: return eqmt6;
            case 7: return eqmt7;
            case 8: return eqmt8;
            case 9: return eqmt9;
            case 10: return eqmt10;
            default: return false;
        }
    }

    private static int PressedNumberKey()
    {
        for (int i = 0; i < 10; i++)
        {
            KeyCode key = ((i != 9) ? ((KeyCode)(49 + i)) : KeyCode.Alpha0);
            KeyCode key2 = ((i != 9) ? ((KeyCode)(257 + i)) : KeyCode.Keypad0);
            if (Input.GetKeyDown(key) || Input.GetKeyDown(key2)) return i;
        }
        return -1;
    }

    public virtual void DeselectWeapon()
    {
        for (int i = 0; i < Extensions.get_length(weaponsInUse); i++)
        {
            if (weaponsInUse[i] != null)
            {
                weaponsInUse[i].gameObject.SendMessage("Deselect", SendMessageOptions.DontRequireReceiver);
                Component[] componentsInChildren = weaponsInUse[i].gameObject.GetComponentsInChildren(typeof(MonoBehaviour));
                int j = 0;
                Component[] array = componentsInChildren;
                for (int num = array.Length; j < num; j++)
                {
                    MonoBehaviour monoBehaviour = array[j] as MonoBehaviour;
                    if ((bool)monoBehaviour) monoBehaviour.enabled = false;
                }
                weaponsInUse[i].gameObject.SetActiveRecursively(false);
            }
        }
        StartCoroutine(Wait());
    }

    public virtual IEnumerator Wait()
    {
        return new _0024Wait_0024448(this).GetEnumerator();
    }

    public virtual void SelectWeapon(int i)
    {
        if (weaponsInUse[i] == null) return;
        
        weaponsInUse[i].gameObject.SetActiveRecursively(true);
        Component[] componentsInChildren = weaponsInUse[i].gameObject.GetComponentsInChildren(typeof(MonoBehaviour));
        int j = 0;
        Component[] array = componentsInChildren;
        for (int num = array.Length; j < num; j++)
        {
            MonoBehaviour monoBehaviour = array[j] as MonoBehaviour;
            if ((bool)monoBehaviour) monoBehaviour.enabled = true;
        }
        weaponsInUse[i].gameObject.SendMessage("DrawWeapon");
        WeaponIndex weaponIndex = (WeaponIndex)weaponsInUse[i].gameObject.transform.GetComponent("WeaponIndex");
        if (weaponIndex != null) weaponToDrop = weaponIndex.setWeapon;
    }

    public virtual void DropWeapon(int index)
    {
        for (int i = 0; i < Extensions.get_length(worldModels); i++)
        {
            if (i == index && worldModels[i] != null)
            {
                Rigidbody rigidbody = UnityEngine.Object.Instantiate(worldModels[i], dropPosition.transform.position, dropPosition.transform.rotation);
                rigidbody.AddRelativeForce(0f, 50f, UnityEngine.Random.Range(100, 200));
            }
        }
    }

    public virtual void Main() { }
}