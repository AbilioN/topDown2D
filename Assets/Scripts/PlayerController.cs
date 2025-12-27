using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{   
    [SerializeField] private float moveSpeed = 1f;
    private Vector2 movement;
    private PlayerControls playerControls;
    private Rigidbody2D rb;
    // Start is called before the first frame update

    private void Awake()
    {
    
        playerControls = new PlayerControls();
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        PlayerInput();
    }

    private void PlayerInput()
    {
        if (playerControls == null)
        {
            Debug.LogWarning("PlayerControls is null in PlayerController.PlayerInput()");
            return;
        }

        // safe-access the generated action
        var moveAction = playerControls.Movement.Move;
        if (moveAction == null)
        {
            Debug.LogWarning("Move action is null in PlayerControls.Movement");
            return;
        }

        // if action is not enabled, try to enable it (defensive)
        if (!moveAction.enabled)
            moveAction.Enable();

        movement = moveAction.ReadValue<Vector2>();

    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        rb.MovePosition(rb.position + movement * (moveSpeed * Time.fixedDeltaTime));
    }
}
