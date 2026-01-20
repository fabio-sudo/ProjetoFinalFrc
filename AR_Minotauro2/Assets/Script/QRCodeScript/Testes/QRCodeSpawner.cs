using System;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARTrackedImageManager))]
public class QRCodeSpawner : MonoBehaviour
{
    public static event Action OnWorldFrozen;

    public GameObject gamePrefab;

    private ARTrackedImageManager manager;
    private GameObject spawned;
    private bool frozen = false;

    void Awake()
    {
        manager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        manager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        manager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var img in args.added)
        {
            if (spawned == null)
                Spawn(img);
        }

        foreach (var img in args.updated)
        {
            if (!frozen && img.trackingState == TrackingState.Tracking)
            {
                Freeze();
            }
        }
    }


    void Spawn(ARTrackedImage img)
    {
        spawned = Instantiate(gamePrefab, img.transform);
        spawned.transform.localPosition = Vector3.up * 0.005f;
        spawned.transform.localRotation = Quaternion.identity;

        if (img.GetComponent<ARAnchor>() == null)
            img.gameObject.AddComponent<ARAnchor>();
    }

    void Freeze()
    {
        spawned.transform.SetParent(null, true);
        spawned.transform.hasChanged = false;

        frozen = true;

        //Debug.Log("🌍 Mundo AR congelado.");

        // 🔔 avisa o resto do jogo
        OnWorldFrozen?.Invoke();


    }
}
