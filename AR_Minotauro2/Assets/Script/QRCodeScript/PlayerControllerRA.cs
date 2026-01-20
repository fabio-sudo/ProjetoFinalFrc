using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerControllerRA : MonoBehaviour
{
    [Header("Movimento Tank")]
    public float moveSpeed = 5f;      // velocidade máxima
    public float turnSpeed = 180f;    // velocidade de giro (graus/s)

    [Header("Pulo")]
    public float jumpForce = 5f;
    public float jumpCooldown = 0.4f;
    private float lastJumpTime = -10f;

    [Header("Coyote / Buffer")]
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.12f;
    private float lastTimeGrounded = -10f;
    private float lastJumpPressedTime = -10f;

    [Header("Gravidade")]
    public float gravity = -9.81f;
    public float groundedForce = -2f;
    public float terminalVelocity = -50f;

    [Header("Partículas")]
    public ParticleSystem[] moveParticles;

    [Header("Áudio")]
    public AudioClip moveClip;

    [Header("Joystick")]
    public GameObject joystickCanvas;

    [Header("Stamina (opcional)")]
    public StaminaBar stamina;

    private CharacterController cc;
    private AudioSource loopSource;

    // inputs
    private float turnInput;          // eixo X do left stick (giro)
    private bool forwardInput;        // input booleano (compatível)
    private bool backwardInput;       // input booleano (compatível)
    private float throttle = 0f;      // -1 (ré) .. 0 .. +1 (acelera) (vem dos gatilhos)

    // física
    private Vector3 velocity;
    private bool wasMovingLastFrame = false;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();

        loopSource = gameObject.AddComponent<AudioSource>();
        loopSource.loop = true;
        loopSource.playOnAwake = false;
        loopSource.volume = 0.15f;
    }

    private void Update()
    {
        // Rotação (giro)
        HandleRotation();

        // Movimento e física vertical
        HandleMovement(); // chama cc.Move()

        // Atualizar tempo que esteve no chão (para coyote)
        if (cc.isGrounded)
            lastTimeGrounded = Time.time;

        // Processar buffer de pulo (se apertou recentemente)
        if (Time.time - lastJumpPressedTime <= jumpBufferTime)
            TryJumpBuffered();

        // Partículas / Áudio / Stamina
        HandleFXAndStamina();
    }

    private void HandleRotation()
    {
        if (Mathf.Abs(turnInput) > 0.001f)
        {
            float angle = turnInput * turnSpeed * Time.deltaTime;
            transform.Rotate(0f, angle, 0f);
        }
    }

    private void HandleMovement()
    {
        Vector3 move = Vector3.zero;

        // Movimento unicamente pelos gatilhos (throttle). 
        // throttle em -1..+1; - -> ré; + -> frente
        if (Mathf.Abs(throttle) > 0.01f)
        {
            move += transform.forward * throttle; // proporcional
        }
        else
        {
            // fallback para compatibilidade com chamadas booleanas externas
            if (forwardInput) move += transform.forward;
            if (backwardInput) move -= transform.forward;
        }

        // aplica velocidade máxima
        // se move for zero, move.normalized resulta em zero; ok.
        move = move.normalized * moveSpeed;

        // Vertical velocity: gravidade
        if (cc.isGrounded)
        {
            if (velocity.y < 0f)
                velocity.y = groundedForce;
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
            if (velocity.y < terminalVelocity)
                velocity.y = terminalVelocity;
        }

        Vector3 finalMove = move + new Vector3(0f, velocity.y, 0f);
        cc.Move(finalMove * Time.deltaTime);
    }

    private void HandleFXAndStamina()
    {
        bool isMoving = (Mathf.Abs(throttle) > 0.01f) || forwardInput || backwardInput;

        foreach (var ps in moveParticles)
        {
            if (ps == null) continue;

            if (isMoving && !ps.isPlaying) ps.Play();
            else if (!isMoving && ps.isPlaying) ps.Stop();
        }

        if (isMoving && cc.isGrounded)
        {
            if (!loopSource.isPlaying && moveClip != null)
            {
                loopSource.clip = moveClip;
                loopSource.Play();
            }
        }
        else
        {
            if (loopSource.isPlaying) loopSource.Stop();
        }

        if (stamina != null)
        {
            if (isMoving && !wasMovingLastFrame)
                stamina.StartDrain();
            else if (!isMoving && wasMovingLastFrame)
                stamina.StopDrain();
        }

        wasMovingLastFrame = isMoving;
    }

    // ---------------- JOYSTICK API ----------------
    // Recebe Vector2 do left stick (x = giro; y é ignorado para tank)
    public void SetMoveInput(Vector2 input)
    {
        // Apenas girar
        turnInput = input.x;
        // NÃO alterar forward/back aqui (será controlado pelos gatilhos via SetThrottle)
    }

    // Compatibilidade com UI ou chamadas diretas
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

    // Recebe throttle analógico (-1..+1). Gatilhos => chama isto
    public void SetThrottle(float v)
    {
        throttle = Mathf.Clamp(v, -1f, 1f);

        // Atualiza booleans compatíveis (caso algum sistema use eles)
        forwardInput = throttle > 0.05f;
        backwardInput = throttle < -0.05f;
    }

    // Jump API: grava o tempo do botão (buffer)
    public void SetJumpInput(bool pressed)
    {
        if (pressed)
            lastJumpPressedTime = Time.time;
    }

    private void TryJumpBuffered()
    {
        bool okCoyote = Time.time - lastTimeGrounded <= coyoteTime;
        if (okCoyote && Time.time >= lastJumpTime + jumpCooldown)
        {
            velocity.y = jumpForce;
            lastJumpTime = Time.time;
            lastJumpPressedTime = -10f; // consome buffer
            // opcional: adicionar efeitos de pulo aqui
        }
    }

    // método legacy (mantido)
    private void TryJump()
    {
        bool okGrounded = cc.isGrounded || (Time.time - lastTimeGrounded <= coyoteTime);
        if (!okGrounded) return;
        if (Time.time < lastJumpTime + jumpCooldown) return;

        velocity.y = jumpForce;
        lastJumpTime = Time.time;
        lastJumpPressedTime = -10f;
    }

    private void OnEnable()
    {
        if (joystickCanvas) joystickCanvas.SetActive(true);
    }

    private void OnDisable()
    {
        if (joystickCanvas) joystickCanvas.SetActive(false);
    }

    public bool IsMoving() => (Mathf.Abs(throttle) > 0.01f) || forwardInput || backwardInput;
    public bool IsGrounded() => cc != null && cc.isGrounded;
}
