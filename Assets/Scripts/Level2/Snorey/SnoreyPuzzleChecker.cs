using UnityEngine;
using TMPro;

public class SnoreyPuzzleChecker : MonoBehaviour
{
    public RoomData.RoomFeature requiredFeature =
        RoomData.RoomFeature.Quiet;

    public TMP_Text resultText;

    void Start()
    {
        if (resultText != null)
        {
            resultText.text = "";
        }
    }

    public bool CheckRoom(RoomData room)
    {
        if (room == null)
        {
            ShowMessage("Please select a room!");
            return false;
        }

        bool isCorrect =
            (room.currentRoomFeatures & requiredFeature)
            == requiredFeature;

        if (isCorrect)
        {
            ShowMessage("Snorey is sleeping happily!");
        }
        else
        {
            ShowMessage("Snorey can't sleep well!");
        }

        return isCorrect;
    }

    void ShowMessage(string message)
    {
        Debug.Log(message);

        if (resultText != null)
        {
            resultText.text = message;
        }
    }
}