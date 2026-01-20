using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float moveSpeed = 5f;
    public float turnSpeed = 180f;
    public float jumpForce = 5f;
    public bool isGround = true;

    [Header("Partículas")]
    public ParticleSystem[] moveParticles;

    [Header("Áudio")]
    public AudioClip jumpClip;
    public AudioClip moveClip;

    private Rigidbody rb;
    private AudioSource loopSource;   // sons em loop (motor andando)
    private AudioSource sfxSource;    // efeitos rápidos (pulo, tiro, explosão)

    private float turnInput;
    private bool runInput;
    private bool backInput;
    private bool jumpInput;

    [Header("Referência do Joystick")]
    public GameObject joystickCanvas;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Cria duas fontes de áudio no Player
        loopSource = gameObject.AddComponent<AudioSource>();
        sfxSource = gameObject.AddComponent<AudioSource>();


        // Configurações de volume
        loopSource.volume = 0.2f; // volume entre 0.0 (mudo) e 1.0 (máximo)
        sfxSource.volume = 0.2f;

        loopSource.loop = true;   // motor sempre em loop
        sfxSource.loop = false;   // sons únicos (pulo, explosão)

        // Trava rotação para não tombar
        //rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    private void Update()
    {
        // --- Partículas e Som do Motor ---
        if (runInput || backInput)
        {
            PlayParticles();
            PlayMoveSound();
        }
        else
        {
            StopParticles();
            StopMoveSound();
        }
    }

    private void FixedUpdate()
    {
        Move();
        Turn();
        Jump();
    }

    private void Move()
    {
        if (runInput)
        {
            Vector3 movement = transform.forward * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + movement);
        }
        else if (backInput)
        {
            Vector3 movement = -transform.forward * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + movement);
        }
    }

    private void Turn()
    {
        float turnAmount = turnInput * turnSpeed * Time.fixedDeltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f, turnAmount, 0f);
        rb.MoveRotation(rb.rotation * turnRotation);
    }

    private void Jump()
    {
        if (jumpInput && isGround)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            PlayJumpSound();
            jumpInput = false;
            isGround = false;//Se está pulando não pula mais
        }
    }

    private void PlayParticles()
    {
        foreach (var ps in moveParticles)
        {
            if (ps != null && !ps.isPlaying) ps.Play();
        }
    }

    private void StopParticles()
    {
        foreach (var ps in moveParticles)
        {
            if (ps != null && ps.isPlaying) ps.Stop();
        }
    }

    // --- Sons ---
    private void PlayJumpSound()
    {
        if (jumpClip != null)
            sfxSource.PlayOneShot(jumpClip); // efeito rápido
    }

    private void PlayMoveSound()
    {
        if (moveClip != null && !loopSource.isPlaying)
        {
            loopSource.volume = 0.1f;
            loopSource.clip = moveClip;
            loopSource.Play();
        }
    }

    private void StopMoveSound()
    {
        if (loopSource.isPlaying)
            loopSource.Stop();
    }

    // --- Métodos públicos para UI ---
    public void SetMoveInput(Vector2 input) { turnInput = input.x; }
    public void SetRunInput(bool input) { runInput = input; }
    public void SetBackInput(bool input) { backInput = input; }
    public void SetJumpInput(bool input) { jumpInput = input; }

    // Ativa/desativa o joystick
    private void OnEnable()
    {
        if (joystickCanvas != null)
            joystickCanvas.SetActive(true);
    }

    private void OnDisable()
    {
        if (joystickCanvas != null)
            joystickCanvas.SetActive(false);
    }

    //===================Colisor
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") )
        {
            isGround = true;//Tocou no chão pode pular
        }

    }


}
