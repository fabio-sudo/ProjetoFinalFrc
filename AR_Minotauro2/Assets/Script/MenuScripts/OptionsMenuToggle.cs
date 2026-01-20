using UnityEngine;

public class OptionsMenuToggle : MonoBehaviour
{
    [Header("Modal de Opções")]
    public GameObject optionsModal;

    public void ToggleOptions()
    {
        if (optionsModal == null) return;

        // alterna ativo / inativo
        optionsModal.SetActive(!optionsModal.activeSelf);
    }
}
