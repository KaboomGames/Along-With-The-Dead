using UnityEngine;
using UnityEngine.InputSystem;
public class PickUpWeapon : MonoBehaviour
{
    #region Variables
    private bool isClose;
    public bool tableWeapon;

    [Header("Stats")]
    public bool isPrimary;
    public int weaponID;
    public int ammoClip;
    public int magazine;
    public int amount;
    public int maxAmmo;

    private WeaponManager wm;
    private InputSystem_Actions inputActions;
    #endregion

    #region Awake/Enable/Disable
    void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }
    #endregion

    #region On Trigger Stay/Exit
    private void OnTriggerStay(Collider other)
    {
        if (other.name == "Player")
        {
            isClose = true;
            wm = other.GetComponent<WeaponManager>();
            model[0].SetActive(false);
            model[1].SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.name == "Player")
        {
            isClose = false;
            wm = null;
            model[0].SetActive(true);
            model[1].SetActive(false);
        }
    }
    #endregion

    #region Interaction Raycast
    [Header("Interaction")]
    public GameObject[] model; //0 nonOutline, 1 Outline
    public void Interacting(WeaponManager weaponManager)
    {
        isClose = true;
        model[0].SetActive(false);
        model[1].SetActive(true);
        wm = weaponManager;
    }

    public void StopInteracting()
    {
        isClose = false;
        model[0].SetActive(true);
        model[1].SetActive(false);
        wm = null;
    }
    #endregion

    private void Start()
    {
        model[0].SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (!isClose) return;

        if (inputActions.Player.Interact.WasPressedThisFrame())
        {
            if (tableWeapon)
            {
                wm.AssignWeapon(isPrimary, weaponID, ammoClip, magazine, amount, maxAmmo);
            }
            else
            {
                if (isPrimary)
                    DropAndPickNewWeapon(true, wm.primaryID, wm.primaryClip, wm.primaryMag, wm.primaryAmount, wm.primaryMax);
                else
                    DropAndPickNewWeapon(false, wm.secondaryID, wm.secondaryClip, wm.secondaryMag, wm.secondaryAmount, wm.secondaryMax);
            }
        }
    }

    #region Drop And Pick New Weapon
    void DropAndPickNewWeapon(bool primary, int id, int clip, int mag, int Amount,int max)
    {
        wm.AssignWeapon(isPrimary, weaponID, ammoClip, magazine, amount, maxAmmo);
        wm.Switch_Weapon(primary);

        isPrimary = primary;
        weaponID = id;
        ammoClip = clip;
        magazine = mag;
        amount = Amount;
        maxAmmo = max;
        model[0].SetActive(true);
        model[1].SetActive(false);
    }
    #endregion
}
