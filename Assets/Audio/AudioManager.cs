using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Music")]
    public AudioClip horrorEnvSound;

    [Header("Zombie SFX")]
    public AudioClip zombieRoar;    // beast-roar-13  → once when chasing starts
    public AudioClip monsterBite;   // monster-bite   → every time zombie hits player

    [Header("Player SFX")]
    public AudioClip playerPain;    // man_in_pain    → when player gets hit
    public AudioClip gunClick;      // handgun-click  → when player shoots

    private AudioSource source;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
        source = GetComponent<AudioSource>();
    }

    void Start()
    {
        if (horrorEnvSound != null)
        {
            source.clip   = horrorEnvSound;
            source.loop   = true;
            source.volume = 0.5f;
            source.Play();
        }
    }

    public void PlayZombieRoar()  { if (zombieRoar  != null) AudioSource.PlayClipAtPoint(zombieRoar,  transform.position); }
    public void PlayMonsterBite() { if (monsterBite != null) AudioSource.PlayClipAtPoint(monsterBite, transform.position); }
    public void PlayPlayerPain()  { if (playerPain  != null) AudioSource.PlayClipAtPoint(playerPain,  transform.position); }
    public void PlayGunClick()    { if (gunClick    != null) AudioSource.PlayClipAtPoint(gunClick,    transform.position); }
}