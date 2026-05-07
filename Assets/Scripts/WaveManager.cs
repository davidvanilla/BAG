using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject zombiePrefab;
    [SerializeField] private GameObject shooterPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int spawnCount = 10;
    [SerializeField] private float spawnRadius = 2f;   // Max distance from the exact spawn point

    [Header("Wave Timing")]
    [SerializeField] private float restTime = 5f;

    [Header("Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip enemyApproaching;
    [SerializeField] private AudioClip headShotSound;
    

    private int aliveZombieCount;
    private bool isResting;

    private void OnEnable()
    {
        GameEvents.OnZombieDied += HandleZombieDead;
        GameEvents.HeadshotSound += HandleHeadShotSound;
    }

    private void OnDisable()
    {
        GameEvents.OnZombieDied -= HandleZombieDead;
        GameEvents.HeadshotSound -= HandleHeadShotSound;
    }

    void Start()
    {
        StartCoroutine(InitialDelay());
    }

    void HandleHeadShotSound()
    {
        audioSource.PlayOneShot(headShotSound);
    }

    private IEnumerator InitialDelay()
    {
        yield return new WaitForSeconds(30f);
        SpawnZombies();
    }
    private void HandleZombieDead()
    {
        aliveZombieCount--;
        Debug.Log($"Zombie died, {aliveZombieCount} remaining");
        if (aliveZombieCount <= 0 && !isResting)
        {
            StartCoroutine(RestThenSpawn());
        }
    }

    private IEnumerator RestThenSpawn()
    {
        isResting = true;
        Debug.Log($"Wave cleared! Resting for {restTime} seconds...");
        yield return new WaitForSeconds(restTime);
        SpawnZombies();
        isResting = false;
    }

    private void SpawnZombies()
    {
        audioSource.PlayOneShot(enemyApproaching);
        Debug.Log($"Spawning {spawnCount} zombies and {spawnCount} shooters...");
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("No spawn points assigned!");
            return;
        }

        // Spawn zombies
        for (int i = 0; i < spawnCount; i++)
        {
            SpawnEnemy(zombiePrefab);
        }

        // Spawn shooters
        for (int i = 0; i < spawnCount; i++)
        {
            SpawnEnemy(shooterPrefab);
        }

        aliveZombieCount = spawnCount * 2;
    }

    /// <summary>
    /// Spawns one enemy at a random spawn point plus a flat circular offset.
    /// </summary>
    private void SpawnEnemy(GameObject prefab)
    {
        // Pick a random spawn point
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        // Generate a random offset on the XZ plane
        Vector3 offset = Random.insideUnitCircle * spawnRadius;   // insideUnitCircle gives Vector2
        Vector3 spawnPosition = spawnPoint.position + new Vector3(offset.x, 0f, offset.y);

        // Keep the original rotation (or you could add a random Y rotation)
        Instantiate(prefab, spawnPosition, spawnPoint.rotation).SetActive(true);
    }
}