using System;
using UnityEngine;

public class RoomData : MonoBehaviour
{
    // Define room features based on the game design document
    [Flags]
    public enum RoomFeature
    {
        None = 0,
        Light = 1,      // Lit room (Required for Poof in Stage 1)
        Dark = 2,       // Dark room (Required for Shadow)
        Quiet = 4,      // Quiet room (Required for Snorey in Stage 2)
        Music = 8,      // Music room (Related to Piano room)
        Warm = 16       // Warm room
    }

    public RoomFeature currentRoomFeatures; // Feature(s) of this specific room
}