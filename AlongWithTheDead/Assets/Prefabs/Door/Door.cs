using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    #region Variables
    [Header("Interaction")]
    public bool interacted;
    public bool locked;
    public GameObject outline;
    public GameObject nonOutline;
    public int counter;
    [HideInInspector] public bool isClosed;
    public bool endSubCampaign;
    public bool playerInSafezone;
    public int newSceneIndex;

    [Header("References")]
    private Interaction_Raycast ir;
    private InputSystem_Actions inputActions;
    private Animator animator;
    public GameData data;

    [Header("SFX")]
    public AudioClip[] clips;
    public float[] clipsVolume;
    private AudioSource source;
    #endregion

    private void Start()
    {
        source = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        inputActions = new InputSystem_Actions();
        inputActions.Player.Enable();

        if (!locked)
        {
            if (counter == 1 && !isClosed)
                animator.Play("Open");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (inputActions.Player.Interact.WasPressedThisFrame() && interacted)
        {
            if (counter == 0)
            {
                animator.Play("Unlock");
                counter++;
            }
            else if (counter == 1)
            {
                if (isClosed)
                {
                    animator.Play("Open");
                    isClosed = false;
                }
                else
                {
                    animator.Play("Close");
                    isClosed = true;
                    StartCoroutine(CheckSafeZone());
                }
            }
        }
    }

    #region Interacting
    public void Interacting(Interaction_Raycast irRef)
    {
        if (!locked)
        {
            ir = irRef;
            outline.SetActive(true);
            nonOutline.SetActive(false);
            interacted = true;
        }
    }

    public void StopInteracting()
    {
        ir = null; 
        outline.SetActive(false);
        nonOutline.SetActive(true);
        interacted = false;
    }
    #endregion

    #region PlaySFX
    public void PlaySFX(int id)
    {
        source.Stop();
        source.clip = clips[id];
        source.volume = clipsVolume[id];
        source.Play();
    }
    #endregion

    #region Check Safe Zone Door
    IEnumerator CheckSafeZone()
    {

        yield return new WaitForSeconds(1f);
        if(endSubCampaign)
            if (playerInSafezone)
            {
                yield return new WaitForSeconds(1f);
                #region Save Temp Data
                PlayerMovement pm = FindObjectOfType<PlayerMovement>();
                WeaponManager wm = FindObjectOfType<WeaponManager>();
                Interaction_Raycast ir = FindObjectOfType<Interaction_Raycast>();
                //Player
                data.health = pm.health;
                //Primary
                data.primaryID = wm.primaryID;
                data.primaryClip = wm.primaryClip;
                data.primaryMag = wm.primaryMag;
                data.primaryAmount = wm.primaryAmount;
                data.primaryMax = wm.primaryMax;
                //Secondary
                data.secondaryID = wm.secondaryID;
                data.secondaryClip = wm.secondaryClip;
                data.secondaryMag = wm.secondaryMag;
                data.secondaryAmount = wm.secondaryAmount;
                data.secondaryMax = wm.secondaryMax;
                //Inventory
                data.itemSprite = ir.itemSprite;
                data.itemID = ir.itemID;
                #endregion
                yield return new WaitForSeconds(1f);
                SceneManager.LoadScene(newSceneIndex);
            }
    }
    #endregion
}
