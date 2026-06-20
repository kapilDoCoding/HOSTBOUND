using UnityEngine;

/// <summary>
/// Main Player Controller - coordinates all player systems
/// </summary>
[RequireComponent(typeof(femaleHealth), typeof(Animator))]
public class Player2 : MonoBehaviour
{
    [Header("References")]
    public femaleHealth playerHealth;  // ← Fixed: was PlayerHealth
    public Animator animator;

    void Start()
    {
        // Auto-find health component
        if (playerHealth == null)
            playerHealth = GetComponent<femaleHealth>();

        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        HandleInput();
    }

    void HandleInput()
    {
        // Shooting
        if (Input.GetMouseButton(0))
        {
            SendMessage("OnTriggerHold", SendMessageOptions.DontRequireReceiver);
        }

        if (Input.GetMouseButtonUp(0))
        {
            SendMessage("OnTriggerReleased", SendMessageOptions.DontRequireReceiver);
        }

        // Reload
        if (Input.GetKeyDown(KeyCode.R))
        {
            SendMessage("Reload", SendMessageOptions.DontRequireReceiver);
        }
    }

    /// <summary>
    /// Called by ZombieAI when player takes damage
    /// </summary>
    public void TakeDamage(float damage)
    {
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage); // ← Now calls femaleHealth

            if (animator != null)
                animator.SetTrigger("TakeDamage");

            if (AudioManager.instance != null)
                AudioManager.instance.PlayPlayerPain();
        }
    }
}