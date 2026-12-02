using System.Collections;
using UnityEngine;

public class SpriteDrag : MonoBehaviour
{
    private Vector3 offset;
    private Vector3 startPosition;

    private Camera mainCamera;
    private PuzzleChecker puzzleChecker;
    private PoofMovement poofMovement;
    private Level1WinManager winManager;

    private bool isReturning = false;
    private bool isSolved = false;
    private bool isDragging = false;

    public float returnDelay = 3f;
    public float returnSpeed = 3f;
    public float disappearDelay = 1.5f;

    void Start()
    {
        mainCamera = Camera.main;
        puzzleChecker = GetComponent<PuzzleChecker>();
        poofMovement = GetComponent<PoofMovement>();

        winManager = FindFirstObjectByType<Level1WinManager>();
    }

    public void SetStartPosition()
    {
        startPosition = transform.position;
    }

    void OnMouseDown()
    {
        if (isReturning || isSolved)
            return;

        if (poofMovement == null ||
            !poofMovement.HasReachedPosition)
            return;

        if (mainCamera == null)
            return;

        isDragging = true;

        Vector3 mousePosition =
            mainCamera.ScreenToWorldPoint(Input.mousePosition);

        mousePosition.z = transform.position.z;
        offset = transform.position - mousePosition;
    }

    void OnMouseDrag()
    {
        if (!isDragging || isReturning || isSolved)
            return;

        Vector3 mousePosition =
            mainCamera.ScreenToWorldPoint(Input.mousePosition);

        mousePosition.z = transform.position.z;
        transform.position = mousePosition + offset;
    }

    void OnMouseUp()
    {
        if (!isDragging || isReturning || isSolved)
            return;

        isDragging = false;

        Vector3 mousePosition =
            mainCamera.ScreenToWorldPoint(Input.mousePosition);

        Collider2D[] hits = Physics2D.OverlapPointAll(
            new Vector2(mousePosition.x, mousePosition.y)
        );

        foreach (Collider2D item in hits)
        {
            RoomData room = item.GetComponent<RoomData>();

            if (room == null)
                continue;

            if (puzzleChecker == null)
                return;

            bool isCorrect = puzzleChecker.CheckRoom(room);

            if (isCorrect)
            {
                isSolved = true;

                if (winManager != null)
                {
                    winManager.GuestSaved();
                }
                else
                {
                    Debug.LogError("Level1WinManager not found!");
                }

                StartCoroutine(DisappearAfterDelay());
            }
            else
            {
                StartCoroutine(ReturnToStart());
            }

            return;
        }

        StartCoroutine(ReturnToStart());
    }

    IEnumerator DisappearAfterDelay()
    {
        yield return new WaitForSecondsRealtime(disappearDelay);

        if (poofMovement != null)
            poofMovement.LeaveQueue();

        gameObject.SetActive(false);
    }

    IEnumerator ReturnToStart()
    {
        isReturning = true;

        yield return new WaitForSeconds(returnDelay);

        while (Vector3.Distance(
            transform.position, startPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                startPosition,
                returnSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = startPosition;
        isReturning = false;
    }
}