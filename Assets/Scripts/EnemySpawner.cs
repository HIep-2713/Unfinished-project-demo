using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    [Header("Spawn Settings")]
    public float initialSpawnInterval = 1.5f;
    public float minSpawnInterval = 0.3f;
    public float difficultyIncreaseRate = 0.1f;
    private float spawnInterval;
    private float spawnTimer;
    private float timeElapsed;

    [Header("Difficulty Settings")]
    public float difficultyStepTime = 5f;
    public int initialEnemiesPerWave = 1;
    public int maxEnemiesPerWave = 10;
    private int enemiesPerWave;

    [Header("Spawn Area")]
    public Transform topSpawn;
    public Transform bottomSpawn;
    public Transform leftSpawn;
    public Transform rightSpawn;

    [Header("Enemy Settings")]
    public float minDistance = 1.5f;

    [Header("Control")]
    public bool canSpawn = false;

    void Start()
    {
        spawnInterval = initialSpawnInterval;
        enemiesPerWave = initialEnemiesPerWave;
    }

    void Update()
    {
        if (!canSpawn) return;

        timeElapsed += Time.deltaTime;

        if (timeElapsed >= difficultyStepTime)
        {
            spawnInterval = Mathf.Max(minSpawnInterval, spawnInterval - difficultyIncreaseRate);
            enemiesPerWave = Mathf.Min(maxEnemiesPerWave, enemiesPerWave + 1);
            timeElapsed = 0f;
        }

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            StartCoroutine(SpawnWave());
            spawnTimer = 0f;
        }
    }

    IEnumerator SpawnWave()
    {
        for (int i = 0; i < enemiesPerWave; i++)
        {
            SpawnEnemy();

            // delay ng?u nhiên gi?a các enemy trong cùng 1 wave
            yield return new WaitForSeconds(Random.Range(0.05f, 0.2f));
        }
    }

    void SpawnEnemy()
    {
        int attempts = 0;
        while (attempts < 10)
        {
            attempts++;

            int side = Random.Range(0, 4);
            Vector3 pos = Vector3.zero;

            switch (side)
            {
                case 0: pos = topSpawn.position; break;
                case 1: pos = bottomSpawn.position; break;
                case 2: pos = leftSpawn.position; break;
                case 3: pos = rightSpawn.position; break;
            }

            Collider2D hit = Physics2D.OverlapCircle(pos, minDistance, LayerMask.GetMask("Enemy"));
            if (hit == null)
            {
                Instantiate(enemyPrefab, pos, Quaternion.identity);
                break;
            }
        }
    }

    public void ClearAllEnemies()
    {
        foreach (var e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            Destroy(e);
        }
    }

    public void RestartSpawn()
    {
        ClearAllEnemies();

        spawnInterval = initialSpawnInterval;
        spawnTimer = 0f;
        timeElapsed = 0f;
        enemiesPerWave = initialEnemiesPerWave;
        canSpawn = true;
    }
}
