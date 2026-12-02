using UnityEngine;

public class PoofMovement : MonoBehaviour
{
    public float startX = -13f;
    public float moveSpeed = 2f;

    public Sprite idleSprite;
    public GameObject needIcon;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private SpriteDrag spriteDrag;

    private PoofQueueManager queueManager;

    private float targetX;
    private float targetY;

    private int slotIndex = -1;

    private bool isMoving = true;
    private bool hasReachedPosition = false;

    public bool HasReachedPosition
    {
        get { return hasReachedPosition && !isMoving; }
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteDrag = GetComponent<SpriteDrag>();

        transform.position = new Vector3(
            startX,
            transform.position.y,
            transform.position.z
        );

        if (needIcon != null)
            needIcon.SetActive(false);

        queueManager = FindFirstObjectByType<PoofQueueManager>();

        if (queueManager == null)
        {
            Debug.LogError("PoofQueueManager not found!");
            return;
        }

        if (spriteDrag != null)
            spriteDrag.enabled = true;

        if (animator != null)
            animator.Play("Poof_Walk");

        queueManager.Register(this);
    }

    public void AssignSlot(
        PoofQueueManager manager,
        int index,
        Vector3 destination)
    {
        queueManager = manager;
        slotIndex = index;

        targetX = destination.x;
        targetY = destination.y;

        isMoving = true;
        hasReachedPosition = false;

        if (animator != null)
        {
            animator.enabled = true;
            animator.Play("Poof_Walk");
        }
    }

    void Update()
    {
        if (!isMoving)
            return;

        Vector3 target = new Vector3(
            targetX,
            targetY,
            transform.position.z
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target) < 0.01f)
        {
            transform.position = target;

            isMoving = false;
            hasReachedPosition = true;

            if (animator != null)
                animator.enabled = false;

            if (spriteRenderer != null && idleSprite != null)
                spriteRenderer.sprite = idleSprite;

            if (needIcon != null)
                needIcon.SetActive(true);

            if (spriteDrag != null)
                spriteDrag.SetStartPosition();

            Debug.Log("Poof reached queue slot: " + slotIndex);
        }
    }

    public void LeaveQueue()
    {
        if (queueManager != null && slotIndex >= 0)
        {
            queueManager.ReleaseSlot(slotIndex, this);
            slotIndex = -1;
        }
    }

    void OnDestroy()
    {
        LeaveQueue();
    }
}