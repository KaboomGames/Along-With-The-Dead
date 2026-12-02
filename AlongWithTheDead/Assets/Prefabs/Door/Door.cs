using UnityEngine;

public class Door : MonoBehaviour
{
    #region Variables
    [Header("Interaction")]
    public bool interacted;
    public GameObject outline;
    public GameObject nonOutline;
    public int counter;
    public bool isClosed;

    [Header("References")]
    private Interaction_Raycast ir;
    private InputSystem_Actions inputActions;
    private Animator animator;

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

        if (counter == 1 && !isClosed)
            animator.Play("Open");
    }

    // Update is called once per frame
    void Update()
    {
        if (inputActions.Player.Interact.WasPressedThisFrame())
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
                }
            }
        }
    }

    #region Interacting
    public void Interacting(Interaction_Raycast irRef)
    {
        ir = irRef;
        outline.SetActive(true);
        nonOutline.SetActive(false);
    }

    public void StopInteracting()
    {
        ir = null; 
        outline.SetActive(false);
        nonOutline.SetActive(true);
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
}
