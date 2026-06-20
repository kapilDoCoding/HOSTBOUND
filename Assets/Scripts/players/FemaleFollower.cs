using UnityEngine.AI;
using UnityEngine;

[RequireComponent(typeof(NavMeshAgent), typeof(femaleHealth), typeof(Animator))]
public class FemaleFollower : MonoBehaviour
{
    [Header("Follow Settings")]
    public Transform target;
    public float followDistance = 2f;
    public float runSpeed = 4f;
    public float walkSpeed = 2f;

    [Header("Sliding Fix")]
    public float moveThreshold = 0.1f;
    public float animBlendSpeed = 5f;

    [Header("Death Settings")]
    public float groundLevel = 0f;
    public string deathTrigger = "Die";

    private NavMeshAgent agent;
    private Animator animator;
    private float currentSpeed = 0f;
    private bool isDead = false;

    void Start()
    {
        // ← Safe null check for NavMeshAgent
        agent = GetComponent<NavMeshAgent>();
        if (agent == null)
        {
            Debug.LogError("NavMeshAgent missing on " + gameObject.name + "! Please add it.");
            return;
        }

        if (!agent.enabled)
        {
            Debug.LogWarning("NavMeshAgent is disabled on " + gameObject.name + ". Enable it in the Inspector.");
        }

        if (agent.enabled)
        {
            agent.updatePosition = true;
            agent.updateRotation = true;
        }

        animator = GetComponent<Animator>();

        if (animator != null)
            animator.applyRootMotion = false;

        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                target = player.transform;
        }
    }

    void Update()
    {
        if (isDead) return;
        if (agent == null) return;      // ← Safe check
        if (!agent.enabled) return;     // ← Agent must be enabled
        if (target == null) return;

        float distance = Vector3.Distance(transform.position, target.position);

        if (distance > followDistance)
        {
            if (agent.enabled)
                agent.isStopped = false;
            if (agent.enabled)
                agent.SetDestination(target.position);

            float targetSpeed = distance > 5f ? 1f : 0.5f;
            currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * animBlendSpeed);
            if (agent.enabled)
                agent.speed = distance > 5f ? runSpeed : walkSpeed;

            if (animator != null)
            {
                bool isMoving = agent.enabled && agent.velocity.magnitude > moveThreshold;
                animator.SetBool("IsRunning", isMoving && distance > 5f);
                animator.SetBool("IsWalking", isMoving && distance <= 5f);
                animator.SetFloat("Speed", currentSpeed);
            }
        }
        else
        {
            if (agent.enabled)
            {
                agent.isStopped = true;
                agent.velocity = Vector3.zero;
            }

            currentSpeed = Mathf.Lerp(currentSpeed, 0f, Time.deltaTime * animBlendSpeed);

            if (animator != null)
            {
                animator.SetBool("IsWalking", false);
                animator.SetBool("IsRunning", false);
                animator.SetFloat("Speed", currentSpeed);
            }
        }

        SnapToGround();
    }

    public void Die()
    {
        isDead = true;

        if (agent != null && agent.enabled) // ← Safe check
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            agent.enabled = false;
        }

        if (animator != null)
        {
            animator.applyRootMotion = false;
            animator.SetBool("IsWalking", false);
            animator.SetBool("IsRunning", false);
            animator.SetTrigger(deathTrigger);
        }

        SnapToGround();
        this.enabled = false;
    }

public void ResetNPC()
{
    isDead        = false;
    this.enabled  = true;

    if (agent != null)
    {
        agent.enabled   = true;
        agent.isStopped = false;
        agent.velocity  = Vector3.zero;
    }

    if (animator != null)
    {
        animator.applyRootMotion = false;
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsRunning", false);
        animator.SetFloat("Speed", 0f);

        // ── ADD THESE THREE LINES ──
        animator.ResetTrigger("Die");           // clear the Die trigger
        animator.Play("Idle", 0, 0f);           // force back to Idle animation
        animator.Update(0f);                    // apply immediately
    }

    gameObject.SetActive(true);
    Debug.Log("[FemaleFollower] NPC Reset!");
}

    void SnapToGround()
    {
        transform.position = new Vector3(
            transform.position.x,
            groundLevel,
            transform.position.z
        );
    }
}