using UnityEngine;

public class PlayerStartController : MonoBehaviour
{
    [Header("Referências")]
    public Transform startLocalPoint;
    public Transform playerTransform;

    private Rigidbody[] playerRigidbodies;
    private CharacterController[] playerCharacterControllers;

    private void Awake()
    {
        if (playerTransform == null)
        {
            var found = transform.Find("Player");
            if (found != null) playerTransform = found;
        }

        if (startLocalPoint == null)
        {
            Debug.LogWarning("[PlayerStartController] startLocalPoint não atribuído. Usando posição atual do player.");
            startLocalPoint = playerTransform;
        }

        if (playerTransform == null)
        {
            Debug.LogError("[PlayerStartController] playerTransform não encontrado! Atribua manualmente no prefab.");
            return;
        }

        // Pega todos os rigidbodies/charactercontrollers que pertencem ao player (incluindo filhos)
        playerRigidbodies = playerTransform.GetComponentsInChildren<Rigidbody>(true);
        playerCharacterControllers = playerTransform.GetComponentsInChildren<CharacterController>(true);
    }

    private void Start()
    {
        ForceToStart();
        DisablePhysics();
        Debug.Log("[PlayerStartController] Start() -> player forçado à posição inicial e física desativada.");
    }

    private void ForceToStart()
    {
        if (playerTransform == null || startLocalPoint == null) return;
        playerTransform.localPosition = startLocalPoint.localPosition;
        playerTransform.localRotation = startLocalPoint.localRotation;
    }

    private void DisablePhysics()
    {
        foreach (var rb in playerRigidbodies)
        {
            if (rb == null) continue;
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }

        foreach (var cc in playerCharacterControllers)
        {
            if (cc == null) continue;
            cc.enabled = false;
        }
    }

    private void EnablePhysics()
    {
        foreach (var rb in playerRigidbodies)
        {
            if (rb == null) continue;
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.constraints = RigidbodyConstraints.None;
        }

        foreach (var cc in playerCharacterControllers)
        {
            if (cc == null) continue;
            cc.enabled = true;
        }
    }

    public void OnTrackingFound()
    {
        Debug.Log("[PlayerStartController] OnTrackingFound() chamado — reposicionando e liberando física.");
        ForceToStart();
        EnablePhysics();
        if (playerTransform != null) playerTransform.gameObject.SetActive(true);
    }

    public void OnTrackingLost()
    {
        Debug.Log("[PlayerStartController] OnTrackingLost() chamado — desativando física e ocultando player.");
        DisablePhysics();
        if (playerTransform != null) playerTransform.gameObject.SetActive(false);
    }
}
