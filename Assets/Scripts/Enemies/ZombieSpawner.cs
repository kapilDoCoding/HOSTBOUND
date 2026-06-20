using UnityEngine;
using System.Collections;

public class ZombieSpawner : MonoBehaviour
{
    [Header("Zombie Settings")]
    public GameObject zombiePrefab;
    public int zombiesPerWave = 3;
    public float timeBetweenWaves = 10f;
    public float timeBetweenSpawns = 1.5f;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Wave Info")]
    public int currentWave = 0;
    public int totalZombiesAlive = 0;
    public bool isSpawning = false;

    void Start()
    {
        if (zombiePrefab == null)
        {
            Debug.LogError("Assign Zombie Prefab!");
            return;
        }
        if (spawnPoints.Length == 0)
        {
            Debug.LogError("Assign Spawn Points!");
            return;
        }

        StartCoroutine(StartNextWave());
    }

    void Update()
    {
        if (!isSpawning && totalZombiesAlive <= 0 && currentWave > 0)
            StartCoroutine(StartNextWave());
    }

    IEnumerator StartNextWave()
    {
        isSpawning = true;
        currentWave++;

        yield return new WaitForSeconds(timeBetweenWaves);

        int count = zombiesPerWave + (currentWave - 1) * 2;

        for (int i = 0; i < count; i++)
        {
            SpawnZombie();
            yield return new WaitForSeconds(timeBetweenSpawns);
        }

        isSpawning = false;
    }

    void SpawnZombie()
    {
        Transform sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
       GameObject zombie = Instantiate(zombiePrefab, sp.position, sp.rotation);
        zombie.tag = "SpawnedZombie";
        totalZombiesAlive++;

        ZombieFollower follower = zombie.GetComponent<ZombieFollower>();
        if (follower != null)
            follower.OnDeath += OnZombieDied;
    }

    void OnZombieDied()
    {
        totalZombiesAlive--;
    }
}
