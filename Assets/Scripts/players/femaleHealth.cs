using UnityEngine;

public class femaleHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    private FemaleFollower follower;
    private Animator animator;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    void Start()
    {
        currentHealth = maxHealth;

        // Get FemaleFollower component
        follower = GetComponent<FemaleFollower>();

        // Get Animator directly on this GameObject
        animator = GetComponent<Animator>();
    }

    public void TakeDamage(float amount)
    {
        if (currentHealth <= 0)
        {
            return;
        }

        currentHealth -= amount;

        if (currentHealth <= 0f)
            Die();
    }

    public void Die()
    {
        currentHealth = 0f;

        // Trigger death animation directly on this GameObject
        if (animator != null)
        {
            animator.SetBool("IsWalking", false);
            animator.SetBool("IsRunning", false);
            animator.SetTrigger("Die");
        }

        // Also call FemaleFollower Die() to disable movement
        if (follower != null)
            follower.Die();
    }
}
