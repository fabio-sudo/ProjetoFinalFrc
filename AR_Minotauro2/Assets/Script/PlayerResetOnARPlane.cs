using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class PlayerResetOnARPlane : MonoBehaviour
{
    public ARPlaneManager planeManager;
    public float checkDelay = 1f; // tempo para resetar
    private bool isOutOfPlane = false;
    private Coroutine resetCoroutine;

    private Vector3 startPos;
    private Quaternion startRot;


    public GameObject explosionPrefab; // prefab da partícula de explosão

    void Start()
    {
        // salva posição inicial para reset
        startPos = transform.position;
        startRot = transform.rotation;
    }

    void Update()
    {
        if (planeManager == null) return;

        bool insidePlane = false;

        foreach (var plane in planeManager.trackables)
        {
            if (plane.boundary == null || plane.boundary.Length == 0)
                continue;

            if (IsPointInPolygon(transform.position, plane.boundary.ToArray()))
            {
                insidePlane = true;
                break;
            }
        }

        if (!insidePlane)
        {
            if (!isOutOfPlane)
            {
                isOutOfPlane = true;
                resetCoroutine = StartCoroutine(WaitAndReset());
            }
        }
        else
        {
            isOutOfPlane = false;
            if (resetCoroutine != null)
            {
                StopCoroutine(resetCoroutine);
                resetCoroutine = null;
            }
        }
    }

    IEnumerator WaitAndReset()
    {
        yield return new WaitForSeconds(checkDelay);
        if (isOutOfPlane)
        {
            // reseta objeto
            transform.position = startPos;
            transform.rotation = startRot;

            //  Instancia partícula de explosão no respawn
            if (explosionPrefab != null)
            {
                GameObject fx = Instantiate(explosionPrefab, startPos, Quaternion.identity);
                Destroy(fx, 3f); // destrói após 3s
            }
        }
    }

    // Função auxiliar: checa se ponto está dentro do polígono do ARPlane
    bool IsPointInPolygon(Vector3 point, Vector2[] polygon)
    {
        Vector2 p = new Vector2(point.x, point.z);
        int j = polygon.Length - 1;
        bool inside = false;

        for (int i = 0; i < polygon.Length; j = i++)
        {
            if (((polygon[i].y > p.y) != (polygon[j].y > p.y)) &&
                (p.x < (polygon[j].x - polygon[i].x) * (p.y - polygon[i].y) / (polygon[j].y - polygon[i].y) + polygon[i].x))
            {
                inside = !inside;
            }
        }
        return inside;
    }
}
