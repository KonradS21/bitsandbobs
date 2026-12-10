using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBehavior : MonoBehaviour
{
    //sound variables
    [SerializeField] AudioClip shootSound;
    [SerializeField] AudioClip reloadSound;
    public GameBehaviour GameManager;
    private GameBehaviour _gameManager;
    [Header("Movement Settings")]
    public float MoveSpeed = 10f;
    public float JumpVelocity = 5f;
    public GameObject scopeOverlay;
    [Header("Camera & Mouse Settings")] 
    public float MouseSensitivity = 0.15f;
    public Transform playerCamera;
    public Camera secondaryCamera; 
    private Camera _mainCameraComponent;
    public Transform OriginPoint;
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
    private bool canFire = true;
    private Rigidbody _rb;
    public float fireDelay = 0.1f; 

    void Start()
    {   
        _gameManager = GameObject.Find("GameManager").GetComponent<GameBehaviour>();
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
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            _gameManager.Health -= 2;
        }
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
        _isShooting = Mouse.current.leftButton.isPressed;
        //_isFiring |= Mouse.current.leftButton.wasPressedThisFrame;
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            if (GameManager != null && GameManager.Ammo < 30)
            {
                GameManager.Ammo = 30;
                if (reloadSound != null)
                {
                    AudioSource.PlayClipAtPoint(reloadSound, transform.position);
                }
                
                Debug.Log("Reloaded!");
            }
        }
        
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
        if (_isShooting && canFire && GameManager !=null && GameManager.Ammo > 0)
        {
            
                AudioSource.PlayClipAtPoint(shootSound, this.transform.position);
                
           

            Quaternion camRotation = playerCamera.transform.rotation;
            Debug.Log(playerCamera.transform.rotation);

            Vector3 shootOffset = new Vector3(0, 0, 2);
            Vector3 shootAngle = camRotation * shootOffset;
            GameObject newBullet = Instantiate(Bullet, OriginPoint.position + shootAngle, playerCamera.transform.rotation * Quaternion.Euler(90, 0, 0));
            Rigidbody BulletRB = newBullet.GetComponent<Rigidbody>();
            BulletRB.linearVelocity = playerCamera.transform.forward * BulletSpeed;
            canFire = false;
            StartCoroutine(waiter(fireDelay));
            GameManager.Ammo--;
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
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            Debug.Log("Reload key pressed!");
            GameManager.Reload();
        }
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

    IEnumerator waiter(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        canFire = true;
    }
}
