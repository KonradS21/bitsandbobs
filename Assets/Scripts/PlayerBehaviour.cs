
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBehavior : MonoBehaviour
{
    [Header("Movement Settings")]
    public float MoveSpeed = 10f;
    public float JumpVelocity = 5f;
    [Header("Mouse Settings")]
    public float MouseSensitivity = 0.15f;
    public Transform playerCamera;
    public float DistanceToGround = 0.1f;
    public LayerMask GroundLayer;
    private CapsuleCollider _col;
    private float _vInput;
    private float _hInput;
    private bool _isJumping;
    private float _yaw;
    private float _pitch;

    private Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();

        _yaw = transform.eulerAngles.y;

        // Lock mouse to the game window
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // WASD movement
    void OnMove(InputValue value)
    {
        Vector2 move = value.Get<Vector2>();

        _vInput = move.y;
        _hInput = move.x;
    }

    // Mouse look
    void OnLook(InputValue value)
    {
        Vector2 look = value.Get<Vector2>();

        _yaw += look.x * MouseSensitivity;
        _pitch -= look.y * MouseSensitivity;

        // Prevent camera from flipping upside down
        _pitch = Mathf.Clamp(_pitch, -80f, 80f);

        if (playerCamera != null)
        {
            playerCamera.localRotation =
                Quaternion.Euler(_pitch, 0f, 0f);
        }
    }
    void Update()
    {
        _isJumping |= Keyboard.current.spaceKey.wasPressedThisFrame;
    }
    void FixedUpdate()
    {
        // Move forwards, backwards and sideways
        Vector3 movement =
            transform.forward * _vInput +
            transform.right * _hInput;

        movement = movement.normalized *
                   MoveSpeed * Time.fixedDeltaTime;

        _rb.MovePosition(_rb.position + movement);
        //jump
        if (_isJumping)
        {
            _rb.AddForce(Vector3.up * JumpVelocity, ForceMode.VelocityChange);
            _isJumping = false;
        }

        // Rotate player horizontally
        Quaternion rotation =
            Quaternion.Euler(0f, _yaw, 0f);

        _rb.MoveRotation(rotation);
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
