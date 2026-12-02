using System.Collections;
using UnityEngine;

public class SnoreyDrag : MonoBehaviour
{
    private Vector3 startPosition;
    private Vector3 offset;

    private Camera mainCamera;

    private bool isMoving = false;
    private bool isDragging = false;
    private bool isSaved = false;

    private SnoreyRunnerMovement runnerMovement;
    private SnoreyMovement normalMovement;

    private HeartManager heartManager;
    private SnoreyGameTimer gameTimer;

    void Start()
    {
        mainCamera = Camera.main;

        startPosition = transform.position;

        runnerMovement = GetComponent<SnoreyRunnerMovement>();
        normalMovement = GetComponent<SnoreyMovement>();

        heartManager = FindFirstObjectByType<HeartManager>();
        gameTimer = FindFirstObjectByType<SnoreyGameTimer>();
    }

    void OnMouseDown()
    {
        if (isMoving || isSaved)
            return;

        if (mainCamera == null)
            return;

        // Check the correct movement component
        if (runnerMovement != null)
        {
            if (!runnerMovement.HasReachedTarget())
                return;
        }
        else if (normalMovement != null)
        {
            if (!normalMovement.HasReachedTarget())
                return;
        }

        isDragging = true;

        if (normalMovement != null)
            normalMovement.enabled = false;

        if (runnerMovement != null)
            runnerMovement.BeginDrag();

        Vector3 mousePosition =
            mainCamera.ScreenToWorldPoint(Input.mousePosition);

        mousePosition.z = transform.position.z;

        offset = transform.position - mousePosition;
    }

    void OnMouseDrag()
    {
        if (!isDragging || isMoving || isSaved)
            return;

        Vector3 mousePosition =
            mainCamera.ScreenToWorldPoint(Input.mousePosition);

        mousePosition.z = transform.position.z;

        transform.position = mousePosition + offset;
    }

    void OnMouseUp()
    {
        if (!isDragging || isMoving || isSaved)
            return;

        isDragging = false;

        Vector3 mousePosition =
            mainCamera.ScreenToWorldPoint(Input.mousePosition);

        Collider2D[] hits = Physics2D.OverlapPointAll(
            new Vector2(mousePosition.x, mousePosition.y)
        );

        foreach (Collider2D item in hits)
        {
            RoomData room = item.GetComponentInParent<RoomData>();

            if (room == null)
                continue;

            bool isQuiet =
                (room.currentRoomFeatures &
                RoomData.RoomFeature.Quiet) != 0;

            bool isMusic =
                (room.currentRoomFeatures &
                RoomData.RoomFeature.Music) != 0;

            if (isQuiet)
            {
                SaveGuest();
                return;
            }

            if (isMusic)
            {
                LoseGuest();
                return;
            }
        }

        StartCoroutine(ReturnToStart());
    }

    void SaveGuest()
    {
        isSaved = true;

        if (runnerMovement != null)
            runnerMovement.MarkSaved();

        if (gameTimer != null)
            gameTimer.GuestSaved();

        Debug.Log("Snorey saved successfully!");

        Destroy(gameObject);
    }

    void LoseGuest()
    {
        isSaved = true;

        if (heartManager != null)
            heartManager.LoseHeart();
        else
            Debug.LogError("HeartManager not found!");

        Debug.Log("Snorey was lost! One heart removed.");

        Destroy(gameObject);
    }

    IEnumerator ReturnToStart()
    {
        isMoving = true;

        Vector3 target = startPosition;

        while (Vector3.Distance(transform.position, target) > 0.02f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                3f * Time.deltaTime
            );

            yield return null;
        }

        transform.position = target;

        isMoving = false;

        if (normalMovement != null)
            normalMovement.enabled = true;

        if (runnerMovement != null)
            runnerMovement.ResumeTimer();
    }
}