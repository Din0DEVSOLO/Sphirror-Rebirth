using UnityEngine;

public class SecretWall : MonoBehaviour
{
    private Animator animator;
    private AudioSource SecretWallSound;

    private bool isOpened;

    [SerializeField] AudioClip WallOpenedClip;

    private bool HasGold =>
        ScoreManager.TargetStarGold > 0 &&
        ScoreManager.scoreAmount >= ScoreManager.TargetStarGold;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        SecretWallSound = GetComponent<AudioSource>();
        if (SecretWallSound == null)
        {
            SecretWallSound = gameObject.AddComponent<AudioSource>();
        }
    }

    private void Update()
    {
        if (isOpened || !HasGold)
            return;

        isOpened = true;

        if (animator != null)
        {
            animator.SetBool("Wall Opening", true);
        }

        if (SecretWallSound != null && WallOpenedClip != null)
        {
            SecretWallSound.PlayOneShot(WallOpenedClip);
        }
    }
}
