using UnityEngine;
using UnityEngine.AI;

public class ZombieAI : MonoBehaviour
{
    [Header("Detection")]
    public float chaseDistance  = 50f;
    public float attackDistance = 2f;

    [Header("Combat")]
    public float attackCooldown = 2.5f;
    public int   attackDamage   = 10;

    [Header("Movement")]
    public float runSpeed = 5f;

    [Header("Health")]
    public int maxHealth = 100;

    [Header("Animation")]
    public string runParam    = "z_run";
    public string attackParam = "Z_attack";
    public string deathParam  = "Z_death";

    private NavMeshAgent agent;
    private Animator     animator;
    private Transform    target;
    private int          currentHealth;
    private bool         isDead;
    private float        lastAttackTime;
    private bool         isAttacking;

    void Start()
    {
        agent    = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        if (agent == null)
        {
            Debug.LogError("NavMeshAgent MISSING on " + gameObject.name);
            enabled = false;
            return;
        }

        if (animator == null)
        {
            Debug.LogError("Animator MISSING on " + gameObject.name);
            enabled = false;
            return;
        }

        agent.speed            = runSpeed;
        agent.angularSpeed     = 360f;
        agent.acceleration     = 12f;
        agent.stoppingDistance = attackDistance - 0.5f;
        agent.updateRotation   = true;
        agent.updatePosition   = true;
        animator.applyRootMotion = false;

        currentHealth = maxHealth;
    }

    void Update()
    {
        if (isDead)  return;
        if (agent == null) return;

        if (isAttacking)
        {
            if (target != null)
            {
                Vector3 dir = target.position - transform.position;
                dir.y = 0f;
                if (dir != Vector3.zero)
                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        Quaternion.LookRotation(dir),
                        15f * Time.deltaTime);
            }
            return;
        }

       if (!agent.enabled || !agent.isOnNavMesh)
        {
            return;
         
        }
        
        target = FindClosestTarget();

        if (target == null)
        {
            Idle();
            return;
        }

        float dist = FlatDistance(transform.position, target.position);

        if (dist <= attackDistance)
            Attack();
        else if (dist <= chaseDistance)
            Chase();
        else
            Idle();
    }

    void Chase()
    {
        isAttacking = false;
        agent.isStopped = false;
        agent.SetDestination(target.position);
        animator.SetBool(runParam, true);
        animator.ResetTrigger(attackParam);
    }

    void Attack()
    {
        agent.isStopped = true;
        agent.velocity  = Vector3.zero;

        if (!isAttacking)
            animator.SetBool(runParam, false);

        Vector3 dir = target.position - transform.position;
        dir.y = 0f;
        if (dir != Vector3.zero)
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(dir),
                15f * Time.deltaTime);

        if (Time.time - lastAttackTime >= attackCooldown)
        {
            lastAttackTime = Time.time;
            isAttacking = true;

            animator.ResetTrigger(attackParam);
            animator.SetTrigger(attackParam);
            DealDamage();
            Invoke(nameof(ResetAttack), attackCooldown * 0.8f);
        }
    }

    void Idle()
    {
        isAttacking = false;
        agent.isStopped = true;
        agent.velocity  = Vector3.zero;
        animator.SetBool(runParam, false);
        animator.ResetTrigger(attackParam);
    }

    Transform FindClosestTarget()
    {
        Transform closest     = null;
        float     closestDist = Mathf.Infinity;

        femaleHealth[] females = FindObjectsOfType<femaleHealth>();
        foreach (femaleHealth f in females)
        {
            if (f == null || f.currentHealth <= 0) continue;
            float d = FlatDistance(transform.position, f.transform.position);
            if (d < closestDist)
            {
                closestDist = d;
                closest     = f.transform;
            }
        }

        Player2[] males = FindObjectsOfType<Player2>();
        foreach (Player2 m in males)
        {
            if (m == null) continue;
            if (m.playerHealth != null &&
                m.playerHealth.currentHealth <= 0) continue;
            float d = FlatDistance(transform.position, m.transform.position);
            if (d < closestDist)
            {
                closestDist = d;
                closest     = m.transform;
            }
        }

        return closest;
    }

    void DealDamage()
    {
        if (isDead || target == null) return;

        float dist = FlatDistance(transform.position, target.position);
        if (dist > attackDistance + 0.5f) return;

        if (AudioManager.instance != null)
            AudioManager.instance.PlayMonsterBite();

        femaleHealth fh = target.GetComponentInChildren<femaleHealth>();
        if (fh == null) fh = target.GetComponentInParent<femaleHealth>();
        if (fh != null && fh.currentHealth > 0)
        {
            fh.TakeDamage(attackDamage);
            return;
        }

        Player2 p2 = target.GetComponentInChildren<Player2>();
        if (p2 == null) p2 = target.GetComponentInParent<Player2>();
        if (p2 != null)
        {
            p2.TakeDamage(attackDamage);
        }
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

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        isDead = true;
        isAttacking = false;
        CancelInvoke(nameof(ResetAttack));
        agent.isStopped = true;
        agent.velocity  = Vector3.zero;
        agent.enabled   = false;
        animator.SetBool(runParam, false);
        animator.SetTrigger(deathParam);
        Destroy(gameObject, 3f);
    }

    void ResetAttack()
    {
        isAttacking = false;
    }

    float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }

    AnimatorControllerParameterType GetParameterType(Animator anim, string paramName)
    {
        for (int i = 0; i < anim.parameterCount; i++)
        {
            if (anim.GetParameter(i).name == paramName)
                return anim.GetParameter(i).type;
        }
        return AnimatorControllerParameterType.Bool;
    }

    bool HasParameter(Animator animator, string paramName)
    {
        for (int i = 0; i < animator.parameterCount; i++)
        {
            if (animator.GetParameter(i).name == paramName)
                return true;
        }
        return false;
    }
}
