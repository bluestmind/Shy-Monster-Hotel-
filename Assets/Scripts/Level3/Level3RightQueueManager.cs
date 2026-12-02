using System.Collections.Generic;
using UnityEngine;

public class Level3RightQueueManager : MonoBehaviour
{
    [Header("Queue Settings")]
    public Transform firstQueuePoint;
    public float slotSpacing = 1.2f;

    private List<GameObject> monsters = new List<GameObject>();

    public void AddMonster(GameObject monster)
    {
        if (monster == null)
            return;

        monsters.Add(monster);
        UpdateQueuePositions();
    }

    public GameObject GetFirstMonster()
    {
        if (monsters.Count == 0)
            return null;

        return monsters[0];
    }

    public void RemoveFirstMonster()
    {
        if (monsters.Count == 0)
            return;

        monsters.RemoveAt(0);
        UpdateQueuePositions();
    }

    private void UpdateQueuePositions()
    {
        if (firstQueuePoint == null)
            return;

        for (int i = 0; i < monsters.Count; i++)
        {
            if (monsters[i] == null)
                continue;

            Vector3 targetPosition =
                firstQueuePoint.position +
                Vector3.right * (i * slotSpacing);

            Level3MonsterMovement movement =
                monsters[i].GetComponent<Level3MonsterMovement>();

            if (movement != null)
            {
                movement.SetDestination(targetPosition);
            }
        }
    }

    public int GetQueueCount()
    {
        return monsters.Count;
    }
}