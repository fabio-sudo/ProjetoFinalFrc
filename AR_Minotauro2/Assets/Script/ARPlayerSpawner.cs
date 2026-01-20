using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARPlaneManager))]
[RequireComponent(typeof(ARRaycastManager))]
public class ARPlayerSpawner : MonoBehaviour
{
    [Header("Referências")]
    public GameObject player;
    public float verticalOffset = 0.05f;
    public float spawnHeight = 0.5f;
    public float descendSpeed = 1f;
    public float minPlaneArea = 0.05f;

    [Header("Partícula de Ativação")]
    public GameObject explosionPrefab;

    private ARPlaneManager planeManager;
    private ARRaycastManager raycastManager;
    private Rigidbody playerRb;
    private bool playerActivated = false;

    void Awake()
    {
        planeManager = GetComponent<ARPlaneManager>();
        raycastManager = GetComponent<ARRaycastManager>();

        if (player != null)
        {
            playerRb = player.GetComponent<Rigidbody>();
            player.SetActive(false);

            if (playerRb != null)
            {
                playerRb.useGravity = false;
                playerRb.isKinematic = true;
            }
        }
    }

    void OnEnable()
    {
        StartCoroutine(WaitForStablePlaneAndSpawn());
    }

    IEnumerator WaitForStablePlaneAndSpawn()
    {
        Debug.Log("🔍 Procurando um plano estável...");

        ARPlane chosenPlane = null;

        // 1. Espera até que um plano válido e estável seja encontrado
        while (chosenPlane == null)
        {
            foreach (var plane in planeManager.trackables)
            {
                if (IsPlaneStable(plane))
                {
                    chosenPlane = plane;
                    break;
                }
            }

            yield return new WaitForSeconds(0.2f);
        }

        Debug.Log("✅ Plano estável detectado!");

        // 2. Faz raycast a partir do centro da tela para garantir ponto exato no plano
        List<ARRaycastHit> hits = new List<ARRaycastHit>();
        if (raycastManager.Raycast(
            new Vector2(Screen.width / 2f, Screen.height / 2f),
            hits,
            TrackableType.Planes))
        {
            Pose hitPose = hits[0].pose;
            yield return StartCoroutine(SpawnPlayerSmooth(hitPose.position, chosenPlane));
        }
        else
        {
            Debug.LogWarning("⚠ Nenhum ponto de raycast válido encontrado.");
        }
    }

    bool IsPlaneStable(ARPlane plane)
    {
        // Área mínima e orientação correta
        if (plane.alignment != PlaneAlignment.HorizontalUp) return false;
        if (plane.size.x * plane.size.y < minPlaneArea) return false;

        // (opcional) poderia medir estabilidade real via histórico de área se quiser ser ultra preciso
        return true;
    }

    IEnumerator SpawnPlayerSmooth(Vector3 hitPosition, ARPlane plane)
    {
        if (player == null) yield break;

        Vector3 targetPos = hitPosition + plane.transform.up * verticalOffset;
        Vector3 startPos = targetPos + Vector3.up * spawnHeight;

        player.transform.position = startPos;
        player.transform.rotation = Quaternion.identity;
        player.SetActive(true);

        if (explosionPrefab != null)
        {
            GameObject fx = Instantiate(explosionPrefab, startPos, Quaternion.identity);
            Destroy(fx, 5f);
        }

        player.transform.position = targetPos;

        if (playerRb != null)
        {
            playerRb.isKinematic = false;
            playerRb.useGravity = true;
        }

        playerActivated = true;
        Debug.Log("🤖 Player spawnou com precisão sobre o plano!");
    }
}