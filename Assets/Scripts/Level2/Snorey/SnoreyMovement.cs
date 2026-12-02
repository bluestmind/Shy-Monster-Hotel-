using UnityEngine;

public class SnoreyMovement : MonoBehaviour
{
    public GameObject needIcon;

    private Animator animator;

    private float targetX;
    private float moveSpeed;

    private bool isMoving = false;
    private bool isFirstArrival = true;
    private bool hasReceivedTarget = false;

    private SnoreySpawner queueSpawner;
    private int queueSlotIndex = -1;

    public bool HasReachedTarget()
    {
        return hasReceivedTarget && !isMoving;
    }

    void Start()
    {
        animator = GetComponent<Animator>();

        if (needIcon != null)
            needIcon.SetActive(false);
    }

    public void SetTarget(
        float newTargetX,
        float speed,
        SnoreySpawner spawner,
        int slotIndex
    )
    {
        targetX = newTargetX;
        moveSpeed = speed;

        queueSpawner = spawner;
        queueSlotIndex = slotIndex;

        hasReceivedTarget = true;
        isMoving = true;

        if (animator != null)
            animator.Play("Snorey_Walk");
    }

    void Update()
    {
        if (!isMoving) return;

        float distance = Mathf.Abs(
            transform.position.x - targetX
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            new Vector3(targetX, transform.position.y, 0f),
            moveSpeed * Time.deltaTime
        );

        if (distance < 0.02f)
        {
            transform.position = new Vector3(
                targetX,
                transform.position.y,
                0f
            );

            isMoving = false;

            if (isFirstArrival)
            {
                isFirstArrival = false;

                if (needIcon != null)
                    needIcon.SetActive(true);

                if (animator != null)
                    animator.Play("Snorey_Yawn", 0, 0f);
            }
        }
    }

    void OnDestroy()
    {
        if (queueSpawner != null && queueSlotIndex >= 0)
        {
            queueSpawner.ReleaseSlot(queueSlotIndex);
            queueSlotIndex = -1;
        }
    }
}