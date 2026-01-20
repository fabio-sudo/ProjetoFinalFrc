using UnityEngine;

public enum TipoColetavel
{
    Pilha,
    Relogio,
    Caveira,
    Ampulheta,
    Moeda
}

[RequireComponent(typeof(Collider))]
public class ColetaveisController : MonoBehaviour
{
    public TipoColetavel tipo;

    [Header("Valores")]
    public int pontos = 10;         // para moedas
    public float staminaValor = 1f; // para pilha/caveira
    public float tempoValor = 5f;   // para ampulheta/relógio (em segundos)

    [Header("SFX Coletaveis")]
    private AudioSource somSfx;
    [SerializeField] private AudioClip somColetavel;


    //==================Testando
    private void Awake()
    {
        somSfx = gameObject.AddComponent<AudioSource>();
        somSfx.spatialBlend = 0f; // 2D (não influencia no volume, mas deixa consistente)
        somSfx.playOnAwake = false;
        somSfx.volume = 0.2f; // <= define volume padrão baixo
    }

    private void Reset()
    {
        // Garante que o collider seja trigger
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Só reage se for o Player
        if (!other.CompareTag("Player")) return;

        GameManager gm = GameManager.Instance;
        if (gm == null)
        {
            Debug.LogWarning("GameManager não encontrado na cena!");
            return;
        }

        switch (tipo)
        {
            case TipoColetavel.Pilha:
                // Aumenta estamina
                gm.AddStamina(staminaValor);
                break;

            case TipoColetavel.Relogio:
                // Reduz o tempo do percurso
                gm.AddTime(tempoValor);
                break;

            case TipoColetavel.Caveira:
                // Reduz estamina
                gm.RemoveStamina(staminaValor);
                break;

            case TipoColetavel.Ampulheta:
                // Aumenta tempo do percurso
                gm.AddTime(tempoValor);
                break;

            case TipoColetavel.Moeda:
                // Pontuação
                gm.AddCoins(1);           // adiciona 1 moeda (usada no cálculo final)
                gm.AddScore(pontos);
                break;

        }
        if (somColetavel != null && !somSfx.isPlaying)
        {
            // desativa colisão
            Collider col = GetComponent<Collider>();
            if (col != null) col.enabled = false;

            // desativa visual (MeshRenderer, etc.)
            foreach (var renderer in GetComponentsInChildren<Renderer>())
                renderer.enabled = false;

            somSfx.volume = 0.3f;
            somSfx.clip = somColetavel;
            somSfx.Play();

            // destrói depois que o som terminar
            Destroy(gameObject, somColetavel.length);
        }
        else
        {
            Destroy(gameObject);
        }

    }
}
