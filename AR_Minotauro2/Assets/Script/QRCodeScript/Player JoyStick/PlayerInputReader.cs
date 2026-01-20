using UnityEngine;
using UnityEngine.InputSystem;

// OBS: essa classe usa a classe gerada "Player" (arquivo auto-gerado pelo Input System).
// Se a sua classe gerada tiver outro nome, substitua "Player" pelo nome correto.
public class PlayerInputReader : MonoBehaviour
{
    [Tooltip("Arraste aqui o GameObject com PlayerControllerRA")]
    public RigidbodyPlayerControllerRA controller;

    private Player input; // classe gerada pelo Input System (ex: Player)

    private void Awake()
    {
        input = new Player();

        // Move (left stick) -> apenas X usado para giro
        input.PlayerMap.Move.performed += ctx => controller.SetMoveInput(ctx.ReadValue<Vector2>());
        input.PlayerMap.Move.canceled += ctx => controller.SetMoveInput(Vector2.zero);

        // Throttle -> 1D Axis composite (LT negative, RT positive)
        input.PlayerMap.Throttle.performed += ctx => controller.SetThrottle(ctx.ReadValue<float>());
        input.PlayerMap.Throttle.canceled += ctx => controller.SetThrottle(0f);

        // Jump -> botão A / buttonSouth
        input.PlayerMap.Jump.started += ctx => controller.SetJumpInput(true);
        // se preferir detectar soltura: input.PlayerMap.Jump.canceled += ctx => controller.SetJumpInput(false);
    }

    private void OnEnable()
    {
        input.PlayerMap.Enable();
    }

    private void OnDisable()
    {
        input.PlayerMap.Disable();
    }

    private void OnDestroy()
    {
        input.Dispose();
    }
}
