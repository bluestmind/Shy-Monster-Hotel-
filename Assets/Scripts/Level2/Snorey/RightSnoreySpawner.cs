using UnityEngine;
using System.Collections;

public class RightSnoreySpawner : MonoBehaviour
{
    public GameObject snoreyPrefab;

    [Header("Guest Settings")]
    public int totalGuests = 5;

    [Header("Spawn Timing")]
    public float minSpawnDelay = 12f;
    public float maxSpawnDelay = 18f;

    [Header("Movement")]
    public float spawnX = 16f;
    public float spawnY = -2.37f;

    public float targetX = 6f;
    public float moveSpeed = 1f;

    private int spawnedGuests = 0;

    void Start()
    {
        StartCoroutine(SpawnGuests());
    }

    IEnumerator SpawnGuests()
    {
        while (spawnedGuests < totalGuests)
        {
            float delay = Random.Range(
                minSpawnDelay,
                maxSpawnDelay
            );

            yield return new WaitForSeconds(delay);

            GameObject guest = Instantiate(
                snoreyPrefab,
                new Vector3(spawnX, spawnY, 0f),
                Quaternion.identity
            );

            SnoreyRunnerMovement runner =
                guest.AddComponent<SnoreyRunnerMovement>();

            runner.targetX = targetX;
            runner.moveSpeed = moveSpeed;

            spawnedGuests++;
        }
    }
}