using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class ARPlaceWithAnchor : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public ARAnchorManager anchorManager;
    public ARPlaneManager planeManager;
    public GameObject objectPrefab;

    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private ARAnchor currentAnchor;

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
                {
                    var hit = hits[0];
                    Pose pose = hit.pose;

                    // Pega o plano onde o toque aconteceu
                    ARPlane hitPlane = planeManager.GetPlane(hit.trackableId);

                    if (hitPlane != null)
                    {
                        // Se já existe uma âncora anterior, destrói ela (para não acumular várias)
                        if (currentAnchor != null)
                        {
                            Destroy(currentAnchor.gameObject);
                            currentAnchor = null;
                        }

                        // Cria nova âncora anexada ao plano
                        ARAnchor anchor = anchorManager.AttachAnchor(hitPlane, pose);
                        if (anchor != null)
                        {
                            Instantiate(objectPrefab, anchor.transform);
                            currentAnchor = anchor;
                        }
                        else
                        {
                            Debug.Log("Falha ao criar âncora!");
                        }
                    }
                }
            }
        }
    }


    // Este método será chamado automaticamente pelo evento TrackablesChanged
    public void OnAnchorsChanged(ARTrackablesChangedEventArgs<ARAnchor> args)
    {
        foreach (var added in args.added)
        {
            Debug.Log("Âncora adicionada: " + added.trackableId);
        }

        foreach (var updated in args.updated)
        {
            Debug.Log("Âncora atualizada: " + updated.trackableId);
        }
    }


}
