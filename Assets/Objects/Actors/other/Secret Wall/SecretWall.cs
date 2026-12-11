using UnityEngine;

public class SecretWall : MonoBehaviour
{
    private Animator animator;
    private bool isOpened;

    private bool HasGold =>
        ScoreManager.TargetStarGold > 0 &&
        ScoreManager.scoreAmount >= ScoreManager.TargetStarGold;

    private void Awake()
    {
        animator = GetComponent<Animator>();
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
    }
}
