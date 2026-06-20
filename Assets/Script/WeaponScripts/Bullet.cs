using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [SerializeField] float timeToDestroy;
    [HideInInspector] public WeaponManager weapon;

    void Start()
    {
        Destroy(gameObject, timeToDestroy);
    }

    void OnCollisionEnter(Collision collision)
    {
        ZombieFollower zombie = collision.gameObject.GetComponentInParent<ZombieFollower>();
        if (zombie != null)
        {
            zombie.TakeDamage(weapon.damage);
            Destroy(gameObject);
            return;
        }

        ZombieAI zombieAI = collision.gameObject.GetComponentInParent<ZombieAI>();
        if (zombieAI != null)
        {
            zombieAI.TakeDamage(weapon.damage);
            Destroy(gameObject);
            return;
        }

        EnemyHealth enemyHealth = collision.gameObject.GetComponentInParent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(weapon.damage);
        }

        Destroy(gameObject);
    }
}
