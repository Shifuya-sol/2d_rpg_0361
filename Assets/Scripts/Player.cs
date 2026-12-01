using UnityEngine;
using UnityEngine.InputSystem;
public class Player : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb;

    [SerializeField]
    private InputAction moveAction;

    [SerializeField]
    private Vector2 movevalue;

    [SerializeField]
    private int movespeed;

    public static Player instance;
    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);

        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    private void Move()
    {
        movevalue = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = movevalue * movespeed;
    }
}
