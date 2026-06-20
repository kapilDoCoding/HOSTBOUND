using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class WeaponAmmo : MonoBehaviour
{
    public int ClipSize;
    public int extraAmmo;
    [HideInInspector] public int currentAmmo;

    public AudioClip magInSound;
    public AudioClip magOutSound;
    public AudioClip slideReleaseSound;

    // Start is called before the first frame update
    void Start()
    {
        currentAmmo = ClipSize;
    }

    public void Reload()
    {
        if (extraAmmo <= 0) return; // No extra ammo to reload

        int ammoNeeded = ClipSize - currentAmmo;

        if (extraAmmo >= ammoNeeded)
        {
            // Enough ammo to fully reload
            extraAmmo -= ammoNeeded;
            currentAmmo = ClipSize;
        }
        else
        {
            // Not enough ammo, use all extra
            currentAmmo += extraAmmo;
            extraAmmo = 0;
        }
    }
}
