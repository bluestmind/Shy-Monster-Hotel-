using UnityEngine;

public class Level3LeftQueueManager : MonoBehaviour
{
    [Header("Queue Settings")]
    public Transform firstSlotPoint;
    public int slotCount = 14;
    public float slotSpacing = 1.2f;

    private GameObject[] occupants;

    void Awake()
    {
        occupants = new GameObject[slotCount];
    }

    public bool TryAssignSlot(GameObject monster)
    {
        if (monster == null)
            return false;

        Level3MonsterMovement movement =
            monster.GetComponent<Level3MonsterMovement>();

        if (movement == null || firstSlotPoint == null)
            return false;

        for (int i = 0; i < occupants.Length; i++)
        {
            if (occupants[i] == null)
            {
                occupants[i] = monster;

                Vector3 targetPosition =
                    firstSlotPoint.position +
                    Vector3.left * (i * slotSpacing);

                movement.RegisterQueueSlot(this, i);
                movement.SetDestination(targetPosition);

                return true;
            }
        }

        return false;
    }

    public void ReleaseSlot(int slotIndex, GameObject monster)
    {
        if (slotIndex < 0 || slotIndex >= occupants.Length)
            return;

        if (occupants[slotIndex] == monster)
        {
            occupants[slotIndex] = null;
        }
    }

    public bool IsSlotOccupied(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= occupants.Length)
            return false;

        return occupants[slotIndex] != null;
    }
}