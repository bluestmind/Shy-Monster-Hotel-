using System.Collections;
using UnityEngine;

public class GuestSpawner : MonoBehaviour
{
    public GameObject poofPrefab;

    public int totalGuests = 9;
    public float spawnInterval = 3.3f;

    void Start()
    {
        StartCoroutine(SpawnGuests());
    }

    IEnumerator SpawnGuests()
    {
        for (int i = 0; i < totalGuests; i++)
        {
            Instantiate(poofPrefab);

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}