using System.Collections;
using UnityEngine;

public class Level3RightSpawner : MonoBehaviour
{
    [Header("Monster Prefabs")]
    public GameObject poofPrefab;
    public GameObject shadowPrefab;

    [Header("Spawn Points")]
    public Transform poofSpawnPoint;
    public Transform shadowSpawnPoint;

    [Header("Wrong Door Destinations")]
    public Transform poofWrongDoorPoint;
    public Transform shadowWrongDoorPoint;

    [Header("Heart Manager")]
    public HeartManager heartManager;

    [Header("Spawn Settings")]
    public int totalMonsters = 6;
    public float minSpawnDelay = 8f;
    public float maxSpawnDelay = 15f;

    private int spawnedCount = 0;

    void Start()
    {
        StartCoroutine(SpawnMonsters());
    }

    IEnumerator SpawnMonsters()
    {
        while (spawnedCount < totalMonsters)
        {
            float delay = Random.Range(
                minSpawnDelay,
                maxSpawnDelay
            );

            yield return new WaitForSeconds(delay);

            bool spawnPoof = Random.value < 0.5f;

            GameObject prefab;
            Transform spawnPoint;
            Transform destination;

            if (spawnPoof)
            {
                prefab = poofPrefab;
                spawnPoint = poofSpawnPoint;
                destination = poofWrongDoorPoint;
            }
            else
            {
                prefab = shadowPrefab;
                spawnPoint = shadowSpawnPoint;
                destination = shadowWrongDoorPoint;
            }

            if (prefab == null || spawnPoint == null ||
                destination == null)
            {
                Debug.LogError("Right Spawner references are missing!");
                yield break;
            }

            GameObject monster = Instantiate(
                prefab,
                spawnPoint.position,
                Quaternion.identity
            );

            SpriteRenderer sr =
                monster.GetComponent<SpriteRenderer>();

            if (sr != null)
                sr.flipX = spawnPoof;

            Level3MonsterMovement movement =
                monster.GetComponent<Level3MonsterMovement>();

            if (movement != null)
            {
                movement.ConfigureRescueTimer(heartManager);
                movement.SetDestination(destination.position);
            }
            else
            {
                Debug.LogError("Level3MonsterMovement is missing!");
                Destroy(monster);
                yield break;
            }

            spawnedCount++;
        }
    }
}