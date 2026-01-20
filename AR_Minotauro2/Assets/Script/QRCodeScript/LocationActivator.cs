using UnityEngine;

public class LocationActivator : MonoBehaviour
{
    public GameObject location;               // arraste o objeto Location
    public float movimentoMinimo = 0.05f;     // sensibilidade
    public float tempoParadoNecessario = 2f;  // segundos parado antes de aparecer

    private Vector3 posAnterior;
    private float tempoParado = 0f;

    void Start()
    {
        posAnterior = transform.position;
        location.SetActive(false); // começa desativado
    }

    void Update()
    {
        // Calcula velocidade estimada
        float velocidade = (transform.position - posAnterior).magnitude / Time.deltaTime;
        bool estaParado = velocidade < movimentoMinimo;

        if (estaParado)
        {
            tempoParado += Time.deltaTime;

            // Ativa apenas se ficou parado tempo suficiente
            if (tempoParado >= tempoParadoNecessario)
                location.SetActive(true);
        }
        else
        {
            // Reset se mover
            tempoParado = 0f;
            location.SetActive(false);
        }

        posAnterior = transform.position;
    }
}
