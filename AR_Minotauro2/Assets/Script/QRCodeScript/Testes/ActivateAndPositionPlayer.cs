//using UnityEngine;

//public class ActivateAndPositionPlayer : MonoBehaviour
//{
//    [Header("Player")]
//    public GameObject player;          // Player que será ativado

//    [Header("Posição Inicial")]
//    public Transform startPosition;    // Posição onde o player deve iniciar

//    private void Start()
//    {
//        if (player == null)
//        {
//            Debug.LogError("[ActivateAndPositionPlayer] Player não definido!");
//            return;
//        }

//        if (startPosition == null)
//        {
//            Debug.LogError("[ActivateAndPositionPlayer] StartPosition não definida!");
//            return;
//        }

//        // Ativar player
//        player.SetActive(true);

//        // Posicionar e rotacionar o player
//        player.transform.SetPositionAndRotation(
//            startPosition.position,
//            startPosition.rotation
//        );
//    }
//}


using UnityEngine;

public class ActivateAndPositionPlayer : MonoBehaviour
{
    [Header("Player")]
    public GameObject player;

    [Header("Posição Inicial")]
    public Transform startPosition;

    void OnEnable()
    {
        QRCodeSpawner.OnWorldFrozen += ActivatePlayer;
    }

    void OnDisable()
    {
        QRCodeSpawner.OnWorldFrozen -= ActivatePlayer;
    }

    void ActivatePlayer()
    {
        if (player == null || startPosition == null)
        {
            Debug.LogError("[ActivateAndPositionPlayer] Referências não definidas!");
            return;
        }

        player.SetActive(true);

        player.transform.SetPositionAndRotation(
            startPosition.position,
            startPosition.rotation
        );

        Debug.Log("🎮 Player iniciado na posição correta.");
    }
}
