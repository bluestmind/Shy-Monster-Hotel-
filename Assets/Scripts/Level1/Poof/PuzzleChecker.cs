using UnityEngine;
using TMPro;

public class PuzzleChecker : MonoBehaviour
{
    public string monsterName = "Poof";

    public RoomData.RoomFeature requiredFeature =
        RoomData.RoomFeature.Light;

    public TMP_Text resultText;

    public Sprite happySprite;
    public Sprite sadSprite;

    public GameObject poofNeed;

    private SpriteRenderer spriteRenderer;

    public static int completedGuests = 0;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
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
            ShowMessage("The first guest is happy!");

            // Count completed guests
            completedGuests++;

            // Save progress and unlock Level 2
            PlayerPrefs.SetInt("SavedLevel", 2);
            PlayerPrefs.Save();

            if (spriteRenderer != null && happySprite != null)
            {
                spriteRenderer.sprite = happySprite;
            }

            if (poofNeed != null)
            {
                poofNeed.SetActive(false);
            }
        }
        else
        {
            ShowMessage("This room is not suitable!");

            if (spriteRenderer != null && sadSprite != null)
            {
                spriteRenderer.sprite = sadSprite;
            }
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