using System.Collections;
using UnityEngine;

public class Level3LeftSpawner : MonoBehaviour
{
    [Header("Monster Prefabs")]
    public GameObject poofPrefab;
    public GameObject shadowPrefab;

    [Header("Spawn Settings")]
    public Transform spawnPoint;
    public Level3LeftQueueManager queueManager;

    public int totalMonsters = 14;
    public float spawnDuration = 90f;
    public float minSpawnDelay = 3f;
    public float maxSpawnDelay = 7f;

    private int spawnedCount = 0;

    void Start()
    {
        StartCoroutine(SpawnMonsters());
    }

    IEnumerator SpawnMonsters()
    {
        float elapsedTime = 0f;

        while (spawnedCount < totalMonsters && elapsedTime < spawnDuration)
        {
            if (queueManager != null &&
                spawnPoint != null &&
                (poofPrefab != null || shadowPrefab != null))
            {
                GameObject prefab =
                    Random.value < 0.5f ? poofPrefab : shadowPrefab;

                if (prefab == null)
                    prefab = poofPrefab != null ? poofPrefab : shadowPrefab;

                GameObject monster = Instantiate(
                    prefab,
                    spawnPoint.position,
                    Quaternion.identity
                );

                if (queueManager.TryAssignSlot(monster))
                {
                    spawnedCount++;
                }
                else
                {
                    Destroy(monster);
                }
            }

            float delay = Random.Range(minSpawnDelay, maxSpawnDelay);
            yield return new WaitForSeconds(delay);
            elapsedTime += delay;
        }
    }
}