using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private Animator animator;

    private Rigidbody2D rb;
    private Vector3 originalScale;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponent<Animator>();

        originalScale = transform.localScale;
        rb.freezeRotation = true;
    }

    void Update()
    {
        HandleAnimations();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseMenu pause = FindAnyObjectByType<PauseMenu>();
            if (pause != null)
                pause.TogglePause();
        }
    }

    void FixedUpdate()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        Vector2 movement = new Vector2(moveX, moveY).normalized;
        rb.linearVelocity = movement * moveSpeed;

        if (moveX > 0)
            transform.localScale = originalScale;
        else if (moveX < 0)
            transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);
    }

    private void HandleAnimations()
    {
        if (animator == null) return;

        bool left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
        bool right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
        bool up = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        bool down = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        bool moving = left || right || up || down;

        animator.SetBool("isWalking", moving);
        animator.SetBool("isWalkingLeft", left);
        animator.SetBool("isWalkingRight", right);
    }

    public Vector3 GetPosition() => transform.position;
}
