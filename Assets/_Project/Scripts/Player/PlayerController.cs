using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public bool IsGrounded => isGrounded;
    public bool ProcessJump => jump;
    public Vector2 MoveInput => moveInput;
    public Vector3 Movement => new(movement.x, 0, movement.z);

    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform playerTransform;

    [Header("Ground Check")]
    [SerializeField] private float groundedOffset = .14f;
    [SerializeField] private float groundedRadius = .28f;
    [SerializeField] private LayerMask groundLayer;
    private bool isGrounded;

    [Header("Gravity")]
    [SerializeField] private float gravity = -15f;
    [SerializeField] private float jumpHeight = 5f;
    private float verticalVelocity;
    private bool jump;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 10f;
    private float playerSpeed = 10f;
    private float playerRotationSpeed = 20f;
    private Vector2 moveInput;
    private Vector3 movement;
    private bool isWalking;
    
    [SerializeField] private CharacterController characterController;
    [SerializeField] private CinemachineInputAxisController cinemachineInputAxisController;

    private InputSystem_Actions inputSystemActions;
    private float cameraXRotation;
    private bool canLookAround = false;

    private void Awake()
    {
        inputSystemActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputSystemActions.Enable();
    }

    private void OnDisable()
    {
        inputSystemActions.Disable();
    }
    private void Update()
    {
        GroundCheck();
        Jump();
        ApplyGravity();
        Move();
        CameraRotation();
        RotatePlayerToFaceMoveDirection();
    }

    private void GroundCheck()
    {
        Vector3 spherePosition = new Vector3(transform.position.x,
            transform.position.y - groundedOffset, transform.position.z);
        isGrounded = Physics.CheckSphere(spherePosition, groundedRadius, groundLayer, QueryTriggerInteraction.Ignore);
    }

    private void Jump()
    {
        if (!isGrounded)
        {
            return;
        }
        jump = inputSystemActions.Player.Jump.IsPressed();
        if (!jump)
        {
            return;
        }
        // the square root of H * -2 * G = how much velocity needed to reach desired height
        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    private void ApplyGravity()
    {
        verticalVelocity += gravity * Time.deltaTime;
        if (isGrounded && verticalVelocity < 0.0f)
        {
            verticalVelocity = -2f;
        }
    }

    private void Move()
    {
        isWalking = !inputSystemActions.Player.Sprint.IsPressed();
        playerSpeed = isWalking ? walkSpeed : sprintSpeed;

        moveInput = inputSystemActions.Player.Move.ReadValue<Vector2>();
        movement = cameraTransform.right * (moveInput.x * playerSpeed) +
                    cameraTransform.forward * (moveInput.y * playerSpeed);
        movement.y = verticalVelocity;
        characterController.Move(movement * Time.deltaTime);
    }

    private void CameraRotation()
    {
        canLookAround = Mouse.current.rightButton.IsPressed();
        cinemachineInputAxisController.enabled = canLookAround;
    }

    private void RotatePlayerToFaceMoveDirection()
    {
        Vector3 playerMoveDirection = movement;
        playerMoveDirection.y = 0;
        if (playerMoveDirection.sqrMagnitude <= 0.001f)
        {
            return;
        }
        Quaternion toRotation = Quaternion.LookRotation(playerMoveDirection, Vector3.up);
        playerTransform.rotation = Quaternion.Slerp(playerTransform.rotation, toRotation, playerRotationSpeed * Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        Color transparentGreen = new Color(0.0f, 1.0f, 0.0f, 0.35f);
        Color transparentRed = new Color(1.0f, 0.0f, 0.0f, 0.35f);

        Gizmos.color = isGrounded ? transparentGreen : transparentRed;
        
        Gizmos.DrawSphere(new Vector3(transform.position.x,
            transform.position.y - groundedOffset, transform.position.z), groundedRadius);
    }
}
