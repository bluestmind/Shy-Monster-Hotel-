using System.Collections;
using UnityEngine;

public class Level3MonsterMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;
    public float arrivalDistance = 0.05f;

    [Header("Animation")]
    public string walkStateName;
    public Sprite idleSprite;

    [Header("Need Icon")]
    public GameObject needIcon;

    [Header("Rescue Timer")]
    public float rescueTime = 4f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private Vector3 targetPosition;
    private bool isMoving;
    private bool hasReachedTarget;

    private Level3LeftQueueManager queueManager;
    private int assignedSlot = -1;

    private bool useRescueTimer;
    private bool rescueTimerActive;
    private bool isResolved;

    private HeartManager heartManager;
    private Level3WinManager winManager;
    private Coroutine rescueCoroutine;

    void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        heartManager = FindObjectOfType<HeartManager>();
        winManager = FindObjectOfType<Level3WinManager>();
    }

    void Start()
    {
        if (needIcon != null)
            needIcon.SetActive(false);
    }

    void Update()
    {
        if (!isMoving)
            return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, targetPosition)
            <= arrivalDistance)
        {
            ReachTarget();
        }
    }

    public void SetDestination(Vector3 destination)
    {
        targetPosition = destination;
        isMoving = true;
        hasReachedTarget = false;

        if (needIcon != null)
            needIcon.SetActive(false);

        if (animator != null)
        {
            animator.enabled = true;
            animator.speed = 1f;

            if (!string.IsNullOrEmpty(walkStateName))
                animator.Play(walkStateName, 0, 0f);
        }
    }

    private void ReachTarget()
    {
        isMoving = false;
        hasReachedTarget = true;

        transform.position = targetPosition;

        if (animator != null)
            animator.enabled = false;

        if (spriteRenderer != null && idleSprite != null)
            spriteRenderer.sprite = idleSprite;

        if (needIcon != null)
            needIcon.SetActive(true);

        if (useRescueTimer)
            StartRescueTimer();
    }

    public void ConfigureRescueTimer(HeartManager manager)
    {
        useRescueTimer = true;
        heartManager = manager;
    }

    private void StartRescueTimer()
    {
        if (rescueTimerActive || isResolved)
            return;

        rescueCoroutine = StartCoroutine(RescueCountdown());
    }

    private IEnumerator RescueCountdown()
    {
        rescueTimerActive = true;

        yield return new WaitForSeconds(rescueTime);

        rescueTimerActive = false;
        ResolveGuest();

        if (heartManager != null)
            heartManager.LoseHeart();
        else
            Debug.LogError("HeartManager is not connected!");

        Destroy(gameObject);
    }

    public void ResolveGuest()
    {
        if (isResolved)
            return;

        isResolved = true;

        if (winManager != null)
            winManager.GuestResolved();
        else
            Debug.LogError("Level3WinManager is not connected!");
    }

    public void StopRescueTimer()
    {
        if (rescueCoroutine != null)
        {
            StopCoroutine(rescueCoroutine);
            rescueCoroutine = null;
        }

        rescueTimerActive = false;
    }

    public bool HasRescueTimer()
    {
        return useRescueTimer;
    }

    public bool HasReachedTarget()
    {
        return hasReachedTarget;
    }

    public void RegisterQueueSlot(
        Level3LeftQueueManager manager,
        int slotIndex)
    {
        queueManager = manager;
        assignedSlot = slotIndex;
    }
    void OnDestroy()
    {
        if (queueManager != null && assignedSlot >= 0)
            queueManager.ReleaseSlot(assignedSlot, gameObject);
    }
}