using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class FootStepsRigidbody : MonoBehaviour
{
    public AudioClip[] concrete;
    public AudioClip[] wood;
    public AudioClip[] dirt;
    public AudioClip[] metal;

    private bool step = true;
    public float audioStepLengthWalk = 0.45f;
    public float audioStepLengthRun = 0.25f;
    public float walkSpeed = 8f;
    public float runSpeed = 12f;

    public SaveTool stScript;
    private Rigidbody rb;
    private AudioSource audioSrc;

    private float SoundVolume => PlayerPrefs.GetFloat("SoundVolume", 1f);
    private bool SoundOn => SoundVolume > 0.01f && (stScript == null || stScript.soundOn != 0);

    public virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
        audioSrc = GetComponent<AudioSource>();

        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();
    }

    public virtual void OnDisable()
    {
        StopAllCoroutines();
        step = true;
    }

    public virtual void OnCollisionStay(Collision col)
    {
        if (!step || rb == null) return;

        bool grounded = false;
        foreach (ContactPoint contactPoint in col.contacts)
        {
            if (contactPoint.normal.y > 0.5f)
            {
                grounded = true;
                break;
            }
        }

        Vector3 velocity = rb.velocity;
        velocity.y = 0f;

        if (grounded && IsMoveInputHeld() && velocity.magnitude >= 1f)
        {
            bool isRunning = Input.GetKey(KeyCode.LeftShift) || MobileInputBridge.IsRunning;

            switch (col.gameObject.tag)
            {
                case "Concrete":
                case "Untagged":
                    StartCoroutine(PlayStepRoutine(concrete, isRunning));
                    break;
                case "Wood":
                    StartCoroutine(PlayStepRoutine(wood, isRunning));
                    break;
                case "Dirt":
                    StartCoroutine(PlayStepRoutine(dirt, isRunning));
                    break;
                case "Metal":
                    StartCoroutine(PlayStepRoutine(metal, isRunning));
                    break;
            }
        }
    }

    private static bool IsMoveInputHeld()
    {
        if (Mathf.Abs(MobileInputBridge.MoveX) > 0.05f || Mathf.Abs(MobileInputBridge.MoveY) > 0.05f)
            return true;

        return Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f;
    }

    private IEnumerator PlayStepRoutine(AudioClip[] clips, bool isRunning)
    {
        if (audioSrc == null || clips == null || clips.Length == 0) yield break;

        if (SoundOn)
        {
            step = false;
            audioSrc.clip = clips[Random.Range(0, clips.Length)];
            audioSrc.volume = (isRunning ? 0.3f : 0.1f) * SoundVolume;
            audioSrc.Play();
            yield return new WaitForSeconds(isRunning ? audioStepLengthRun : audioStepLengthWalk);
            step = true;
        }
    }

    public virtual void Main() { }
}