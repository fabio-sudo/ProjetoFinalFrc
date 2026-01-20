using Unity.Cinemachine; // se usar Cinemachine
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class FinishTrigger : MonoBehaviour
{
    [Header("Sons")]
    public AudioClip[] audioClips; // [0]=winner, [1]=fogos etc
    [Range(0f, 1f)] public float audioVolume = 0.8f;
    public bool playClipsSequentially = true;

    [Header("Partículas")]
    public ParticleSystem[] effectsPrefabs; // confete, fogos, faíscas...
    public Transform[] effectPositions; // deixe vazio para usar transform.position

    [Header("Top10 extras")]
    public ParticleSystem[] top10ExtraEffects; // efeitos extras se entrar no top10
    public bool spawnTop10ExtrasIfTop10 = true;

    [Header("Câmera / Impulso")]
    public CinemachineImpulseSource impulseSource; // opcional
    public float impulseForce = 1f;

    [Header("Timing")]
    [Tooltip("Delay em segundos (tempo real) antes de chamar GameManager.FinishGame() — dá tempo para efeitos/áudio começarem.")]
    public float delayRealtimeBeforeFinish = 1f;

    private AudioSource audioSource;
    private bool finished = false;

    public Animator playerAnimator;
    public string winTriggerName = "Win"; // nome do trigger

    [Header("Joystick da Cena (arraste no Inspector)")]
    [SerializeField] private GameObject joystick;

    private void Reset()
    {
        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 0 = 2D
        audioSource.volume = audioVolume;
        audioSource.ignoreListenerPause = true; // garante que o som toque mesmo se AudioListener for pausado


        if (joystick == null)
            joystick = GameObject.Find("Joystick"); // opcional, só se você não arrastar no Inspector
    }

    private void OnTriggerEnter(Collider other)
    {


        joystick.SetActive(false);


        if (finished) return;
        if (!other.CompareTag("Player")) return;

        finished = true;

        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger(winTriggerName);
        }

        // spawn de partículas + configuração para usar unscaled time
        SpawnEffects();

        // toca áudio (em tempo real, sem depender do timescale)
        if (audioClips != null && audioClips.Length > 0)
        {
            if (playClipsSequentially)
                StartCoroutine(PlayClipsSequentiallyRealtime());
            else
                PlayAllClipsAtOnce();
        }

        if (impulseSource != null && impulseForce != 0f)
            impulseSource.GenerateImpulse(impulseForce);

        // chama FinishGame após um pequeno delay em tempo real para dar tempo ao efeito/áudio começar
        StartCoroutine(DoFinishAfterDelay());
    }

    // nova versão de SpawnEffects que força useUnscaledTime nos prefabs instanciados
    private void SpawnEffects()
    {
        Vector3[] spawnPositions;
        if (effectPositions != null && effectPositions.Length > 0)
        {
            spawnPositions = new Vector3[effectPositions.Length];
            for (int i = 0; i < effectPositions.Length; i++)
                spawnPositions[i] = effectPositions[i].position;
        }
        else
        {
            spawnPositions = new Vector3[] { transform.position };
        }

        foreach (var prefab in effectsPrefabs)
        {
            if (prefab == null) continue;
            foreach (var pos in spawnPositions)
            {
                ParticleSystem p = Instantiate(prefab, pos, Quaternion.identity);

                // força o uso de unscaled time (ignora Time.timeScale)
                try
                {
                    var main = p.main;
#if UNITY_2019_3_OR_NEWER
                    main.useUnscaledTime = true;
#endif
                }
                catch { /* se por algum motivo não for possível, não quebra */ }

                p.Play();
                Destroy(p.gameObject, GetParticleDuration(p));
            }
        }

        // verifica se já está no top10 (antes mesmo do jogador salvar o nome)
        bool isTop = false;
        if (LeaderboardManager.Instance != null && GameManager.Instance != null)
        {
            int finalScore = GameManager.Instance.CalculateFinalScore();
            isTop = LeaderboardManager.Instance.IsTop10(finalScore);
        }

        if (isTop && spawnTop10ExtrasIfTop10)
        {
            foreach (var prefab in top10ExtraEffects)
            {
                if (prefab == null) continue;
                foreach (var pos in spawnPositions)
                {
                    ParticleSystem p = Instantiate(prefab, pos, Quaternion.identity);
                    try
                    {
                        var main = p.main;
#if UNITY_2019_3_OR_NEWER
                        main.useUnscaledTime = true;
#endif
                    }
                    catch { }
                    p.Play();
                    Destroy(p.gameObject, GetParticleDuration(p));
                }
            }
        }
    }

    private float GetParticleDuration(ParticleSystem ps)
    {
        if (ps == null) return 5f;
        var main = ps.main;

        // tenta obter valores robustos para duração
        float duration = main.duration;
        float lifetime = 0f;

        // startLifetime pode ser constant ou curva; tentamos ler constantMax quando disponível
        try
        {
            lifetime = main.startLifetime.constantMax;
        }
        catch
        {
            // fallback
            lifetime = main.startLifetime.constant;
        }

        float total = duration + lifetime;
        if (total <= 0f) total = 5f;
        return total + 0.2f;
    }

    // Realtime coroutine para tocar clips em sequência (não dependente do timeScale)
    private IEnumerator PlayClipsSequentiallyRealtime()
    {
        audioSource.volume = audioVolume;
        foreach (var clip in audioClips)
        {
            if (clip == null) continue;
            audioSource.clip = clip;
            audioSource.Play();
            // espera o tempo real do clip (independente do timescale)
            yield return new WaitForSecondsRealtime(clip.length);
        }
    }

    // Play all at once (PlayOneShot é independente do timescale)
    private void PlayAllClipsAtOnce()
    {
        foreach (var clip in audioClips)
        {
            if (clip == null) continue;
            audioSource.PlayOneShot(clip, audioVolume);
        }
    }

    // coroutine que espera um delay em tempo real e depois chama FinishGame
    private IEnumerator DoFinishAfterDelay()
    {
        // espera em tempo real para que efeitos/sons comecem
        if (delayRealtimeBeforeFinish > 0f)
            yield return new WaitForSecondsRealtime(delayRealtimeBeforeFinish);

        if (GameManager.Instance != null)
            GameManager.Instance.FinishGame();
    }

    // método público para spawnar extras (chamar após salvar nome no Top10)
    public void SpawnTop10ExtraEffects()
    {
        Vector3 pos = transform.position;
        if (effectPositions != null && effectPositions.Length > 0)
            pos = effectPositions[0].position;

        foreach (var prefab in top10ExtraEffects)
        {
            if (prefab == null) continue;
            ParticleSystem p = Instantiate(prefab, pos, Quaternion.identity);
            try
            {
                var main = p.main;
#if UNITY_2019_3_OR_NEWER
                main.useUnscaledTime = true;
#endif
            }
            catch { }
            p.Play();
            Destroy(p.gameObject, GetParticleDuration(p));
        }
    }
}
