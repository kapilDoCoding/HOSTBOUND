using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ZombieFollower : MonoBehaviour
{
    [Header("Follow Settings")]
    public float followDistance = 2f;
    public float runSpeed = 5f;

    [Header("Detection")]
    public float detectionRange = 50f;

    [Header("Animation")]
    public string runAnimParam = "z_run";
    public string attackAnimParam = "Z_attack";
    public float attackCooldown = 2f;
    public int attackDamage = 10;

    [Header("Health")]
    public int maxHealth = 100;

    private NavMeshAgent agent;
    private Animator animator;
    private Transform target;
    private int currentHealth;
    private bool isDead;
    public System.Action OnDeath;
    private float lastAttackTime;
    private bool isAttacking;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        if (agent == null)
        {
            Debug.LogError("NavMeshAgent missing on " + gameObject.name);
            return;
        }

        if (animator == null)
        {
            Debug.LogError("Animator missing on " + gameObject.name);
            return;
        }

        agent.speed = runSpeed;
        agent.stoppingDistance = followDistance - 0.5f;
        agent.angularSpeed = 120f;
        agent.updatePosition = true;
        agent.updateRotation = true;
        animator.applyRootMotion = false;

        currentHealth = maxHealth;
    }

    void Update()
    {
        if (isDead) return;
        if (agent == null) return;

        if (isAttacking)
        {
            if (target != null)
            {
                Vector3 dir = target.position - transform.position;
                dir.y = 0f;
                if (dir != Vector3.zero)
                {
                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        Quaternion.LookRotation(dir),
                        15f * Time.deltaTime);
                }
            }
            return;
        }

        target = FindClosestTarget();

        if (target == null)
        {
            Idle();
            return;
        }

        float distance = FlatDistance(transform.position, target.position);
        bool targetAlive = IsTargetAlive(target);

        if (!targetAlive || distance > detectionRange)
        {
            Idle();
            return;
        }

        if (distance <= followDistance)
        {
            Attack();
        }
        else
        {
            Follow();
        }
    }

    void Follow()
    {
        isAttacking = false;
        if (agent.enabled)
        {
            agent.isStopped = false;
            agent.SetDestination(target.position);
        }

        if (animator != null)
        {
            animator.SetBool(runAnimParam, true);
            animator.ResetTrigger(attackAnimParam);
        }
    }

    void Attack()
    {
        if (agent.enabled)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }

        Vector3 dir = target.position - transform.position;
        dir.y = 0f;
        if (dir != Vector3.zero)
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(dir),
                15f * Time.deltaTime);

        if (animator != null)
            animator.SetBool(runAnimParam, false);

        if (Time.time - lastAttackTime >= attackCooldown)
        {
            lastAttackTime = Time.time;
            isAttacking = true;
            animator.ResetTrigger(attackAnimParam);
            animator.SetTrigger(attackAnimParam);
            DealDamage();

            Invoke(nameof(ResetAttack), attackCooldown * 0.8f);
        }
    }

    void Idle()
    {
        isAttacking = false;
        if (agent.enabled)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }
        if (animator != null)
        {
            animator.SetBool(runAnimParam, false);
            animator.ResetTrigger(attackAnimParam);
        }
    }

    Transform FindClosestTarget()
    {
        Transform closest = null;
        float closestDist = Mathf.Infinity;

        femaleHealth[] females = FindObjectsOfType<femaleHealth>();
        foreach (femaleHealth f in females)
        {
            if (f == null) continue;

            float d = FlatDistance(transform.position, f.transform.position);
            if (d < closestDist && d <= detectionRange)
            {
                closestDist = d;
                closest = f.transform;
            }
        }

        Player2[] players = FindObjectsOfType<Player2>();
        foreach (Player2 p in players)
        {
            if (p == null) continue;

            float d = FlatDistance(transform.position, p.transform.position);
            if (d < closestDist && d <= detectionRange)
            {
                closestDist = d;
                closest = p.transform;
            }
        }

        return closest;
    }

    bool IsTargetAlive(Transform target)
    {
        femaleHealth fh = target.GetComponent<femaleHealth>();
        if (fh != null) return fh.currentHealth > 0;

        Player2 p2 = target.GetComponent<Player2>();
        if (p2 != null && p2.playerHealth != null)
            return p2.playerHealth.currentHealth > 0;

        return true;
    }

    void DealDamage()
    {
        if (isDead || target == null) return;

        float dist = FlatDistance(transform.position, target.position);
        if (dist > followDistance + 0.5f) return;

        femaleHealth fh = target.GetComponent<femaleHealth>();
        if (fh != null && fh.currentHealth > 0)
        {
            fh.TakeDamage(attackDamage);
            return;
        }

        Player2 p2 = target.GetComponent<Player2>();
        if (p2 != null)
        {
            p2.TakeDamage(attackDamage);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        if (currentHealth <= 0) Die();
    }

    void ResetAttack()
    {
        isAttacking = false;
    }

    void Die()
    {
        isDead = true;
        isAttacking = false;
        CancelInvoke(nameof(ResetAttack));

        if (agent != null)
        {
            agent.isStopped = true;
            agent.velocity  = Vector3.zero;
            agent.enabled   = false;
        }

        if (animator != null)
        {
            animator.SetBool(runAnimParam, false);
            animator.SetTrigger("Z_death");
        }

        OnDeath?.Invoke();
       // Destroy(gameObject, 3f); Do not destroy It will completly detroy Object ye nii krna hai
          Invoke(nameof(DisableZombie), 3f);
    }
        void DisableZombie()
      {
        gameObject.SetActive(false);
      }

    float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }

    public void OnAttackHit()
    {
        DealDamage();
    }

    public void OnAttackEnd()
    {
        isAttacking = false;
        CancelInvoke(nameof(ResetAttack));
    }
}
