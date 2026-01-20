using UnityEngine;

public class UICanvasControllerInput : MonoBehaviour
{
    [Header("Output - arraste o Player aqui (opcional) ou arraste o script específico)")]
    public PlayerController playerController;       // seu script antigo com Rigidbody
    public RigidbodyPlayerControllerRA playerControllerRA;   // script RA (CharacterController)

    private void Start()
    {
        // tentativa prática: se o usuário arrastou o GameObject Player no lugar destes campos, nada a fazer.
        // Se ambos nulos, tentamos buscar um Player no Scene com esses scripts.
        if (playerController == null && playerControllerRA == null)
        {
            var possible = GameObject.FindWithTag("Player");
            if (possible != null)
            {
                playerController = possible.GetComponent<PlayerController>();
                playerControllerRA = possible.GetComponent<RigidbodyPlayerControllerRA>();
            }
        }
    }

    // Joystick movimento (apenas rotação do corpo)
    public void VirtualMoveInput(Vector2 virtualMoveDirection)
    {
        if (playerControllerRA != null)
            playerControllerRA.SetMoveInput(virtualMoveDirection);
        else if (playerController != null)
            playerController.SetMoveInput(virtualMoveDirection);
        else
            Debug.LogWarning("Nenhum PlayerController atribuído em UICanvasControllerInput (Move).");
    }

    // Botão de pulo
    public void VirtualJumpInput(bool virtualJumpState)
    {
        if (playerControllerRA != null)
            playerControllerRA.SetJumpInput(virtualJumpState);
        else if (playerController != null)
            playerController.SetJumpInput(virtualJumpState);
        else
            Debug.LogWarning("Nenhum PlayerController atribuído em UICanvasControllerInput (Jump).");
    }

    // Botão de correr
    public void VirtualRunInput(bool virtualRunState)
    {
        if (playerControllerRA != null)
            playerControllerRA.SetRunInput(virtualRunState);
        else if (playerController != null)
            playerController.SetRunInput(virtualRunState);
        else
            Debug.LogWarning("Nenhum PlayerController atribuído em UICanvasControllerInput (Run).");
    }

    // Botão de ré
    public void VirtualBackInput(bool virtualRunState)
    {
        if (playerControllerRA != null)
            playerControllerRA.SetBackInput(virtualRunState);
        else if (playerController != null)
            playerController.SetBackInput(virtualRunState);
        else
            Debug.LogWarning("Nenhum PlayerController atribuído em UICanvasControllerInput (Back).");
    }
}
