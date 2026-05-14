using UnityEngine;

public class GuardPatrol : MonoBehaviour
{
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float patrolDistance = 4f;
    [SerializeField] private Animator animator;

    private Vector3 startPos;
    private int direction = 1;
    private Vector3 originalScale;

    void Start()
    {
        startPos = transform.position;
        originalScale = transform.localScale;

        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        Patrol();
    }

    private void Patrol()
    {
        transform.position += Vector3.right * direction * patrolSpeed * Time.deltaTime;

        float distanceTravelled = transform.position.x - startPos.x;

        if (distanceTravelled >= patrolDistance)
        {
            direction = -1;
            Flip();
        }
        else if (distanceTravelled <= -patrolDistance)
        {
            direction = 1;
            Flip();
        }

        if (animator != null)
            animator.SetBool("isWalking", true);
    }

    private void Flip()
    {
        transform.localScale = new Vector3(
            -Mathf.Sign(direction) * Mathf.Abs(originalScale.x),
            originalScale.y,
            originalScale.z
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerDeath death = collision.GetComponent<PlayerDeath>();
            if (death != null)
                death.Die();
        }
    }
}
