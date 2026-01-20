using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class RigidbodyPlayerControllerRA : MonoBehaviour
{
    [Header("Movimento Tank")]
    public float moveSpeed = 5f;
    public float turnSpeed = 180f;

    [Header("Pulo")]
    public float jumpForce = 6f;
    public float jumpCooldown = 0.4f;
    private float lastJumpTime = -10f;

    [Header("Coyote / Buffer")]
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.12f;
    private float lastTimeGrounded = -10f;
    private float lastJumpPressedTime = -10f;

    [Header("Detecção do Chão")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("Partículas")]
    public ParticleSystem[] moveParticles;

    [Header("Áudio")]
    public AudioClip moveClip;

    [Header("Joystick")]
    public GameObject joystickCanvas;

    [Header("Stamina (opcional)")]
    public StaminaBar stamina;

    Rigidbody rb;
    CapsuleCollider capsule;
    AudioSource loopSource;

    // inputs
    float turnInput;
    bool forwardInput;
    bool backwardInput;
    float throttle;

    bool wasMovingLastFrame;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // 🔥 Fix definitivo do giro sozinho
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ |
                         RigidbodyConstraints.FreezeRotationY;

        loopSource = gameObject.AddComponent<AudioSource>();
        loopSource.loop = true;
        loopSource.playOnAwake = false;

        if (groundCheck == null)
        {
            GameObject gc = new GameObject("groundCheck");
            gc.transform.SetParent(transform);
            gc.transform.localPosition = new Vector3(0, -capsule.height * 0.5f, 0);
            groundCheck = gc.transform;
        }
    }

    void Update()
    {
        // pulo com buffer
        if (Time.time - lastJumpPressedTime <= jumpBufferTime)
            TryJumpBuffered();

        HandleFXAndStamina();
    }

    void FixedUpdate()
    {
        HandleRotation();
        HandleMovement();
    }

    private void HandleRotation()
    {
        if (Mathf.Abs(turnInput) > 0.01f)
        {
            float angle = turnInput * turnSpeed * Time.fixedDeltaTime;
            transform.Rotate(0, angle, 0);
        }
    }

    private void HandleMovement()
    {
        Vector3 dir = Vector3.zero;

        if (Mathf.Abs(throttle) > 0.01f)
            dir = transform.forward * throttle;
        else
        {
            if (forwardInput) dir += transform.forward;
            if (backwardInput) dir -= transform.forward;
        }

        dir = dir.normalized * moveSpeed;

        Vector3 vel = rb.linearVelocity;
        vel.x = dir.x;
        vel.z = dir.z;

        rb.linearVelocity = vel;
    }

    // ------------------------------- INPUTS ----------------------------
    public void SetMoveInput(Vector2 input)
    {
        turnInput = input.x;
    }

    public void SetRunInput(bool v)
    {
        forwardInput = v;
        if (v) backwardInput = false;
    }

    public void SetBackInput(bool v)
    {
        backwardInput = v;
        if (v) forwardInput = false;
    }

    public void SetThrottle(float v)
    {
        throttle = Mathf.Clamp(v, -1f, 1f);
        forwardInput = throttle > 0.05f;
        backwardInput = throttle < -0.05f;
    }

    public void SetJumpInput(bool pressed)
    {
        if (pressed)
            lastJumpPressedTime = Time.time;
    }

    private void TryJumpBuffered()
    {
        if (!IsGrounded()) return;
        if (Time.time < lastJumpTime + jumpCooldown) return;

        Vector3 v = rb.linearVelocity;
        v.y = 0;
        rb.linearVelocity = v;

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        lastJumpTime = Time.time;
        lastJumpPressedTime = -10f;
    }

    // ------------------------------- FX ----------------------------
    private void HandleFXAndStamina()
    {
        bool isMoving = (Mathf.Abs(throttle) > 0.01f) || forwardInput || backwardInput;
        bool grounded = IsGrounded();

        foreach (var ps in moveParticles)
        {
            if (ps == null) continue;

            if (isMoving && grounded && !ps.isPlaying) ps.Play();
            else if ((!isMoving || !grounded) && ps.isPlaying) ps.Stop();
        }
    }

    // ------------------------------- UTILS ----------------------------

    bool IsGrounded()
    {
        return Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
    }


    //Joy Stick Ativar
    private void OnEnable()
    {
        if (joystickCanvas) joystickCanvas.SetActive(true);
    }

    private void OnDisable()
    {
        if (joystickCanvas) joystickCanvas.SetActive(false);
    }
}
