using UnityEngine;
using System.Collections;

public class SnoreySpawner : MonoBehaviour
{
    public GameObject snoreyPrefab;

    public int totalGuests = 10;

    public float minSpawnDelay = 1f;
    public float maxSpawnDelay = 4f;

    public float spawnX = -13f;
    public float waitX = -6f;
    public float waitY = 0f;

    public float queueSpacing = 0.8f;
    public float moveSpeed = 2f;

    private bool[] occupiedSlots;
    private int spawnedGuests = 0;

    void Start()
    {
        occupiedSlots = new bool[totalGuests];

        StartCoroutine(SpawnGuests());
    }

    int FindFreeSlot()
    {
        for (int i = 0; i < occupiedSlots.Length; i++)
        {
            if (!occupiedSlots[i])
            {
                return i;
            }
        }

        return -1;
    }

    public void ReleaseSlot(int slotIndex)
    {
        if (slotIndex >= 0 &&
            slotIndex < occupiedSlots.Length)
        {
            occupiedSlots[slotIndex] = false;

            Debug.Log("Queue slot released: " + slotIndex);
        }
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

            int freeSlot = FindFreeSlot();

            while (freeSlot == -1)
            {
                yield return null;
                freeSlot = FindFreeSlot();
            }

            occupiedSlots[freeSlot] = true;

            GameObject guest = Instantiate(
                snoreyPrefab,
                new Vector3(spawnX, waitY, 0f),
                Quaternion.identity
            );

            SnoreyMovement movement =
                guest.GetComponent<SnoreyMovement>();

            if (movement != null)
            {
                float targetX =
                    waitX - (freeSlot * queueSpacing);

                movement.SetTarget(
                    targetX,
                    moveSpeed,
                    this,
                    freeSlot
                );
            }

            spawnedGuests++;
        }
    }
}