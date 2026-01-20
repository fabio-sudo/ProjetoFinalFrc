using Unity.Cinemachine;
using UnityEngine;

public class DropPoints : MonoBehaviour
{
    [Header("Dano do Carro")]
    public int coinsLostOnHit = 10;
    public AudioClip hitCarClip;

    [Header("FX Prefabs")]
    public GameObject coinBurstPrefab;
    public GameObject floatingTextPrefab;

    private AudioSource sfxSource;
    private CinemachineImpulseSource _impulseSource;

    private void Start()
    {
        _impulseSource = GetComponent<CinemachineImpulseSource>();

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.volume = 0.7f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Car"))
            return;

        // Treme a câmera
        if (_impulseSource != null)
            _impulseSource.GenerateImpulse();

        // Perde moedas
        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(-coinsLostOnHit);

        // Som de batida
        if (hitCarClip != null)
            sfxSource.PlayOneShot(hitCarClip);

        // Partículas em cima do player
        if (coinBurstPrefab != null)
        {
            Instantiate(
                coinBurstPrefab,
                transform.position + Vector3.up * 1f,
                Quaternion.identity
            );
        }

        // -------- TEXTO FLUTUANTE --------
        if (floatingTextPrefab != null)
        {
            GameObject txtObj = Instantiate(
                floatingTextPrefab,
                transform.position,     // posição do Player
                Quaternion.identity
            );

            FloatingText ft = txtObj.GetComponent<FloatingText>();
            if (ft != null)
                ft.Init(transform, "-" + coinsLostOnHit);  // segue o Player
        }
    }
}
