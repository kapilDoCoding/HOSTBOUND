using UnityEngine;

[RequireComponent(typeof(AudioSource), typeof(WeaponAmmo))]
public class WeaponManager : MonoBehaviour
{
    [Header("Fire Rate")]
    [SerializeField] float fireRate;
    [SerializeField] bool semiAuto;
    float fireRateTimer;

    [Header("Bullet Properties")]
    [SerializeField] GameObject bullet;
    [SerializeField] Transform barrelPos;
    [SerializeField] float bulletVelocity;
    [SerializeField] int bulletPerShot;
    [SerializeField] public int damage = 10;

    [Header("Audio")]
    [SerializeField] AudioClip gunShot;
    AudioSource audioSource;

    AimStateManager aim;
    WeaponAmmo ammo;

    bool isReady = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        aim = GetComponentInParent<AimStateManager>();
        ammo = GetComponent<WeaponAmmo>();
        fireRateTimer = fireRate;

        if (ammo == null)
            Debug.LogError("WeaponAmmo component missing on: " + gameObject.name);

        if (aim == null)
            Debug.LogError("AimStateManager not found in parent of: " + gameObject.name);

        if (barrelPos == null)
            Debug.LogError("BarrelPos not assigned in Inspector on: " + gameObject.name);

        if (audioSource == null)
            Debug.LogError("AudioSource component missing on: " + gameObject.name);

        if (bullet == null)
            Debug.LogError("Bullet prefab not assigned in Inspector on: " + gameObject.name);

        isReady = ammo != null && aim != null && barrelPos != null
                  && audioSource != null && bullet != null;
    }

    void Update()
    {
        if (!isReady) return;

        if (ShouldFire()) Fire();
    }

    bool ShouldFire()
    {
        fireRateTimer += Time.deltaTime;
        if (fireRateTimer < fireRate) return false;
        if (ammo.currentAmmo <= 0) return false;
        if (semiAuto && Input.GetKeyDown(KeyCode.Mouse0)) return true;
        if (!semiAuto && Input.GetKey(KeyCode.Mouse0)) return true;
        return false;
    }

    void Fire()
    {
        fireRateTimer = 0;

        if (aim != null && aim.aimPos != null)
            barrelPos.LookAt(aim.aimPos);

        if (gunShot != null)
            audioSource.PlayOneShot(gunShot);

        ammo.currentAmmo--;

        for (int i = 0; i < bulletPerShot; i++)
        {
            GameObject currentBullet = Instantiate(bullet, barrelPos.position, barrelPos.rotation);
            Rigidbody rb = currentBullet.GetComponent<Rigidbody>();
            Bullet bulletScript = currentBullet.GetComponent<Bullet>();

            if (rb != null)
                rb.AddForce(barrelPos.forward * bulletVelocity, ForceMode.Impulse);
            else
                Debug.LogError("Rigidbody missing on bullet prefab!");

            if (bulletScript != null)
                bulletScript.weapon = this;
        }
    }
}
