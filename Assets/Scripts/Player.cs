using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb;

    [SerializeField]
    private InputAction moveAction;

    [SerializeField]
    private Vector2 moveValue;

    [SerializeField]
    private int moveSpeed = 7;

    public static Player instance;

    private Animator animator;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        DontDestroyOnLoad(gameObject);

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        moveAction = InputSystem.actions.FindAction("Move");
    }

    void Update()
    {
        Move();
    }

    private void Move()
    {
        moveValue = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = moveValue * moveSpeed;

        animator.SetFloat("MoveX", moveValue.x);
        animator.SetFloat("MoveY", moveValue.y);

        if (moveValue != Vector2.zero)
        {
            animator.SetFloat("LastMoveX", moveValue.x);
            animator.SetFloat("LastMoveY", moveValue.y);
        }

        ClampPositiom();
    }

    private void ClampPositiom()
    {
        Vector3 downLeft = MapManager.instance.TheMap.localBounds.min;
        Vector3 topRight = MapManager.instance.TheMap.localBounds.max;

        float clampX = Mathf.Clamp(transform.position.x, downLeft.x, topRight.x);
        float clampY = Mathf.Clamp(transform.position.y, downLeft.y, topRight.y);

        transform.position = new Vector3(clampX, clampY, 0f);
    }
}
