using UnityEngine;
using UnityEngine.InputSystem.XR;

public class MovableMonolith : MonoBehaviour
{
    private AudioSource MonolithSound;
    private Animator animator;

    [SerializeField] AudioClip GongClip;
    [SerializeField] AudioClip ClosedClip;
    [SerializeField] AudioClip OpenClip;
    [SerializeField] AudioClip PuzzleCompleteClip;
    [SerializeField] Light GemLight;


    private string GempPurple = "Gem Purple";

    private void Awake()
    {
        animator = GetComponent<Animator>();

        MonolithSound = GetComponent<AudioSource>();
        if (MonolithSound == null)
        {
            MonolithSound = gameObject.AddComponent<AudioSource>();
        }
    }

    private void Start()
    {
        if (PlayerPrefs.HasKey(GempPurple))

        {
            GemLight.enabled = true;

            MonolithSound.clip = PuzzleCompleteClip;
            MonolithSound.Play();
        }

        else GemLight.enabled = false;
      
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Blue Sphere"))
        {

            if (PlayerPrefs.HasKey(GempPurple))
            {

                animator.SetBool("Monolith Moving", true);
                MonolithSound.clip = GongClip;
                MonolithSound.Play();
                GemLight.enabled = false;

            }

            else MonolithSound.clip = ClosedClip;
            MonolithSound.Play();

        }

    }


}
