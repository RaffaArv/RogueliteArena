using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform playerTarget;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float spawnRadius = 12f;
    [SerializeField] private int maxEnemies = 15;

    private Health playerHealth;
    private float nextSpawnTime;
    private int currentEnemyCount;

    private void Awake()
    {
        if (playerTarget != null)
        {
            playerHealth = playerTarget.GetComponent<Health>();
        }
    }

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.OnDeath += StopSpawning;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnDeath -= StopSpawning;
    }

    private void Update()
    {
        if (playerTarget == null || enemyPrefab == null) return;

        if (Time.time >= nextSpawnTime && currentEnemyCount < maxEnemies)
        {
            nextSpawnTime = Time.time + spawnInterval;
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        // mengambil titik acak di tepi lingkaran 2D
        Vector2 randomDir = Random.insideUnitCircle.normalized;

        if (randomDir == Vector2.zero) randomDir = Vector2.right;

        // mengubah posisi ke 3D (x dan z) sejauh spawnRadius dari posisi player saat ini
        Vector3 spawnOffset = new Vector3(randomDir.x, 0f, randomDir.y) * spawnRadius;
        Vector3 spawnPos = playerTarget.position + spawnOffset;

        // memunculkan muduh di posisi tersebut
        GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        currentEnemyCount++;

        if (enemy.TryGetComponent<Health>(out Health enemyHealth))
        {
            enemyHealth.OnDeath += () => currentEnemyCount--;
        }
    }

    private void StopSpawning()
    {
        enabled = false;
    }
}
