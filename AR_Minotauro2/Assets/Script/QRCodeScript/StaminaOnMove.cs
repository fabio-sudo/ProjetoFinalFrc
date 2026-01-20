using UnityEngine;

public class StaminaOnMove : MonoBehaviour
{
    public StaminaBar stamina;             // arraste a barra aqui
    public float minSpeedToDrain = 0.1f;   // velocidade mínima para drenar
    public bool ignoreVerticalMovement = true; // ignora movimento Y para evitar falso positivo

    private Vector3 lastPosition;

    private void Start()
    {
        lastPosition = transform.position;
    }

    private void Update()
    {
        if (stamina == null) return;

        // Calcula deslocamento desde o último frame
        Vector3 pos = transform.position;

        // Opcional: ignorar Y (evita drenar quando o player "salta" visualmente)
        if (ignoreVerticalMovement)
        {
            pos.y = lastPosition.y;
        }

        Vector3 delta = pos - lastPosition;
        float distance = delta.magnitude;

        // Velocidade estimada
        float speed = distance / Time.deltaTime;

        bool isMoving = speed > minSpeedToDrain;

        if (isMoving)
            stamina.StartDrain();
        else
            stamina.StopDrain();

        // Atualiza a posição
        lastPosition = transform.position;
    }
}
