using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rd;

    [SerializedField]
    private InputAction moveAction;

    [SerializedField]
    private Vector2 moveVaule;

    [SerializedField]
    private int moveSpeed;

    public static Player instance;
    private Func<Rigidbody2D> rb;
    private InputAction moveAction;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        DontDestroyOnLoad(gameObject);

        rb = GetComponent<Rigidbody2D>;
        moveAction = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    private void Move()
    {
        moveValue = moveAction.ReadVaile
    }
}
