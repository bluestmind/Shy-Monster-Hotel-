using System.Collections;
using UnityEngine;

public class SnoreyRunnerMovement : MonoBehaviour
{
    public float moveSpeed = 1f;
    public float targetX = 5f;
    public float disappearDelay = 4f;

    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private bool isMoving = true;
    private bool isSaved = false;
    private bool isBeingDragged = false;
    private bool hasLost = false;

    private GameObject needIcon;
    private Coroutine disappearCoroutine;
    private HeartManager heartManager;

    public bool HasReachedTarget()
    {
        return !isMoving && !isSaved && !hasLost;
    }

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        heartManager = FindFirstObjectByType<HeartManager>();

        if (spriteRenderer != null)
            spriteRenderer.flipX = true;

        Transform icon = transform.Find("NeedIcon");

        if (icon != null)
        {
            needIcon = icon.gameObject;
            needIcon.SetActive(false);
        }

        if (animator != null)
            animator.Play("Snorey_Walk");
    }

    void Update()
    {
        if (!isMoving || isSaved || isBeingDragged)
            return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            new Vector3(targetX, transform.position.y, 0f),
            moveSpeed * Time.deltaTime
        );

        if (Mathf.Abs(transform.position.x - targetX) < 0.02f)
        {
            transform.position = new Vector3(
                targetX,
                transform.position.y,
                0f
            );

            isMoving = false;

            if (needIcon != null)
                needIcon.SetActive(true);

            if (animator != null)
            {
                animator.Play("Snorey_Yawn", 0, 0f);
                animator.speed = 0f;
            }

            disappearCoroutine = StartCoroutine(
                DisappearAfterDelay()
            );
        }
    }

    IEnumerator DisappearAfterDelay()
    {
        yield return new WaitForSeconds(disappearDelay);

        if (!isSaved && !isBeingDragged && !hasLost)
        {
            hasLost = true;

            Debug.Log("Snorey was not saved in time! One heart removed.");

            if (heartManager != null)
                heartManager.LoseHeart();
            else
                Debug.LogError("HeartManager not found!");

            Destroy(gameObject);
        }
    }

    public void BeginDrag()
    {
        if (!HasReachedTarget())
            return;

        isBeingDragged = true;

        if (disappearCoroutine != null)
        {
            StopCoroutine(disappearCoroutine);
            disappearCoroutine = null;
        }
    }

    public void MarkSaved()
    {
        isSaved = true;
        isBeingDragged = false;

        if (disappearCoroutine != null)
        {
            StopCoroutine(disappearCoroutine);
            disappearCoroutine = null;
        }
    }

    public void ResumeTimer()
    {
        if (isSaved || hasLost)
            return;

        isBeingDragged = false;

        if (disappearCoroutine != null)
            StopCoroutine(disappearCoroutine);

        disappearCoroutine = StartCoroutine(
            DisappearAfterDelay()
        );
    }
}