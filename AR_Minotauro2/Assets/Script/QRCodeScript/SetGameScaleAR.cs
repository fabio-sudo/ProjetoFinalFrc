using UnityEngine;

public class SetGameScaleAR : MonoBehaviour
{
    [Header("Escala do jogo em RA (tamanho de mesa)")]
    public Vector3 escalaDesejada = new Vector3(0.03f, 0.03f, 0.03f);

    // Chamado quando o objeto é habilitado (toda vez que o AR "spawnar" o prefab)
    private void OnEnable()
    {
        AplicarEscala();
    }

    // Se quiser garantir também quando a cena inicia
    private void Start()
    {
        AplicarEscala();
    }

    private void AplicarEscala()
    {
        transform.localScale = escalaDesejada;
    }
}
