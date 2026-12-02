using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Level3MonsterDrag : MonoBehaviour
{
    [Header("Monster Settings")]
    public RoomData.RoomFeature requiredFeature;

    private Camera mainCamera;
    private Level3MonsterMovement movement;
    private HeartManager heartManager;

    private Vector3 startPosition;
    private Vector3 dragOffset;
    private bool isDragging;

    void Awake()
    {
        mainCamera = Camera.main;
        movement = GetComponent<Level3MonsterMovement>();
        heartManager = FindObjectOfType<HeartManager>();
    }

    void OnMouseDown()
    {
        if (mainCamera == null)
            return;

        if (movement != null && !movement.HasReachedTarget())
            return;

        startPosition = transform.position;

        Vector3 mousePosition = GetMouseWorldPosition();
        dragOffset = transform.position - mousePosition;

        isDragging = true;
    }

    void OnMouseDrag()
    {
        if (!isDragging || mainCamera == null)
            return;

        transform.position = GetMouseWorldPosition() + dragOffset;
    }

    void OnMouseUp()
    {
        if (!isDragging)
            return;

        isDragging = false;

        Collider2D[] hits = Physics2D.OverlapPointAll(
            GetMouseWorldPosition()
        );

        RoomData room = null;

        foreach (Collider2D hit in hits)
        {
            if (hit == GetComponent<Collider2D>())
                continue;

            room = hit.GetComponent<RoomData>();

            if (room != null)
                break;
        }

        if (room == null)
        {
            transform.position = startPosition;
            return;
        }

        bool correctRoom =
            (room.currentRoomFeatures & requiredFeature)
            == requiredFeature;

        if (correctRoom)
        {
            if (movement != null)
            {
                movement.StopRescueTimer();
                movement.ResolveGuest();
            }

            Destroy(gameObject);
            return;
        }

        if (movement != null && movement.HasRescueTimer())
        {
            transform.position = startPosition;
        }
        else
        {
            if (movement != null)
                movement.ResolveGuest();

            if (heartManager != null)
                heartManager.LoseHeart();

            Destroy(gameObject);
        }
    }

    Vector3 GetMouseWorldPosition()
    {
        Vector3 position = mainCamera.ScreenToWorldPoint(
            Input.mousePosition
        );

        position.z = transform.position.z;

        return position;
    }
}