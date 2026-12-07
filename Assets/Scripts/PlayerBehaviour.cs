using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBehavior : MonoBehaviour
{
    //sound variables
    [SerializeField] AudioClip shootSound;
    private bool _isPlaying = false;

    [Header("Movement Settings")]
    public float MoveSpeed = 10f;
    public float JumpVelocity = 5f;
    public GameObject scopeOverlay;
    [Header("Camera & Mouse Settings")] 
    public float MouseSensitivity = 0.15f;
    public Transform playerCamera;
    public Camera secondaryCamera; 
    private Camera _mainCameraComponent; 

    public float DistanceToGround = 0.1f;
    public LayerMask GroundLayer;
    public GameObject Bullet;
    public float BulletSpeed = 100f;
    private bool _isShooting;
    private CapsuleCollider _col;
    private float _vInput;
    private float _hInput;
    private bool _isJumping;
    private float _yaw;
    private float _pitch;
    private bool _isFiring;
    private Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _col = GetComponent<CapsuleCollider>();
        _yaw = transform.eulerAngles.y;

        
        if (playerCamera != null)
        {
            _mainCameraComponent = playerCamera.GetComponent<Camera>();
        }

        // <--- Ensure main camera starts on and secondary starts off
        if (_mainCameraComponent != null) _mainCameraComponent.enabled = true;
        if (secondaryCamera != null) secondaryCamera.enabled = false;
        if (scopeOverlay != null) scopeOverlay.SetActive(false);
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

        // <--- Add this block so the second camera tilts up and down too
        if (secondaryCamera != null)
        {
            secondaryCamera.transform.localRotation =
                Quaternion.Euler(_pitch, 0f, 0f);
        }
    }



    void Update()
    {
        _isJumping |= Keyboard.current.spaceKey.wasPressedThisFrame;
        _isShooting |= Mouse.current.leftButton.isPressed;
        _isFiring |= Mouse.current.leftButton.wasPressedThisFrame;

        // <--- Switch cameras while holding Right Mouse Button (or swap to Keyboard.current.cKey.isPressed)
        if (_mainCameraComponent != null && secondaryCamera != null)
        {
            bool isHoldingCamButton = Mouse.current.rightButton.isPressed;
            _mainCameraComponent.enabled = !isHoldingCamButton;
            secondaryCamera.enabled = isHoldingCamButton;

            if (scopeOverlay != null)
            {
                scopeOverlay.SetActive(isHoldingCamButton);
            }
        }
    }

    void FixedUpdate()
    {
        if (_isShooting)
        {
            if (!_isPlaying)
            {
                AudioSource.PlayClipAtPoint(shootSound, this.transform.position);
                _isPlaying = true;
            }

            Vector3 shootOffset = new Vector3(0, 0, 1);
            Vector3 shootAngle = playerCamera.transform.rotation * shootOffset;
            GameObject newBullet = Instantiate(Bullet, this.transform.position + shootAngle, playerCamera.transform.rotation);
            Rigidbody BulletRB = newBullet.GetComponent<Rigidbody>();
            BulletRB.linearVelocity = playerCamera.transform.forward * BulletSpeed;
        }
        _isShooting = false;

        // Move forwards, backwards and sideways
        Vector3 movement =
            transform.forward * _vInput +
            transform.right * _hInput;

        movement = movement.normalized *
                   MoveSpeed * Time.fixedDeltaTime;

        _rb.MovePosition(_rb.position + movement);

        // Jump
        if (_isJumping && IsGrounded())
        {
            _rb.AddForce(Vector3.up * JumpVelocity, ForceMode.VelocityChange);
            _isJumping = false;
        }

        // Rotate player horizontally
        Quaternion rotation =
            Quaternion.Euler(0f, _yaw, 0f);

        _rb.MoveRotation(rotation);
    }

    private bool IsGrounded()
    {
        Vector3 capsuleBottom = new Vector3(_col.bounds.center.x, _col.bounds.min.y, _col.bounds.center.z);
        return Physics.CheckCapsule(_col.bounds.center, capsuleBottom,
         DistanceToGround, GroundLayer,
            QueryTriggerInteraction.Ignore);
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void disableSound()
    {
        _isPlaying = false;
        Debug.LogFormat("Sound is disabled {0}", _isPlaying);
    }
}
