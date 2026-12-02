using System.Collections.Generic;
using UnityEngine;

public class PoofQueueManager : MonoBehaviour
{
    public Transform firstWaitPoint;
    public float queueSpacing = 1.5f;

    private Dictionary<int, PoofMovement> occupiedSlots =
        new Dictionary<int, PoofMovement>();

    public void Register(PoofMovement guest)
    {
        if (guest == null)
            return;

        int slot = 0;

        // Find the first empty slot
        while (occupiedSlots.ContainsKey(slot))
        {
            slot++;
        }

        occupiedSlots.Add(slot, guest);

        guest.AssignSlot(
            this,
            slot,
            GetSlotPosition(slot)
        );

        Debug.Log("Poof assigned to queue slot: " + slot);
    }

    public Vector3 GetSlotPosition(int slot)
    {
        return new Vector3(
            firstWaitPoint.position.x - slot * queueSpacing,
            firstWaitPoint.position.y,
            firstWaitPoint.position.z
        );
    }

    public void ReleaseSlot(int slot, PoofMovement guest)
    {
        if (occupiedSlots.ContainsKey(slot) &&
            occupiedSlots[slot] == guest)
        {
            occupiedSlots.Remove(slot);

            Debug.Log("Queue slot released: " + slot);
        }
    }
}