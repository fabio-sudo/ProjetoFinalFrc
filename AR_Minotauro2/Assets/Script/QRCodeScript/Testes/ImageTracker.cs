using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ImageTracker : MonoBehaviour
{
    [SerializeField] private ARTrackedImageManager trackedImageManager;
    [SerializeField] private GameObject prefab;

    private readonly Dictionary<string, GameObject> spawnedObjects = new();

    private void Awake()
    {
        if (trackedImageManager == null)
            trackedImageManager = GetComponent<ARTrackedImageManager>();

        if (trackedImageManager == null)
            Debug.LogWarning("[ImageTracker] trackedImageManager n�o atribu�do.");
        if (prefab == null)
            Debug.LogWarning("[ImageTracker] prefab n�o atribu�do.");
    }

    private void OnEnable()
    {
        if (trackedImageManager != null)
            trackedImageManager.trackedImagesChanged += OnChanged;
    }

    private void OnDisable()
    {
        if (trackedImageManager != null)
            trackedImageManager.trackedImagesChanged -= OnChanged;
    }

    private void OnChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var t in args.added) SpawnOrUpdate(t);
        foreach (var t in args.updated) SpawnOrUpdate(t);
        foreach (var t in args.removed) Remove(t);
    }

    private void SpawnOrUpdate(ARTrackedImage trackedImage)
    {
        if (trackedImage == null) return;

        string imageName = trackedImage.referenceImage.name;
        if (string.IsNullOrEmpty(imageName))
            imageName = trackedImage.trackableId.ToString();

        bool isTracked = trackedImage.trackingState == TrackingState.Tracking;
        Debug.Log($"[ImageTracker] SpawnOrUpdate: {imageName} - {trackedImage.trackingState}");

        if (!spawnedObjects.ContainsKey(imageName))
        {
            if (prefab == null)
            {
                Debug.LogError("[ImageTracker] prefab est� null � n�o foi poss�vel instanciar.");
                return;
            }

            // Instancia DESATIVADO para evitar f�sica sendo aplicada no mesmo frame
            GameObject obj = Instantiate(prefab);
            obj.SetActive(false); // muito importante

            // torna filho do trackedImage e ajusta transform local
            obj.transform.SetParent(trackedImage.transform, worldPositionStays: false);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = Vector3.one * 0.05f;

            // trava imediatamente todos os rigidbodies/charactercontrollers do prefab
            LockPhysicsRecursively(obj);

            spawnedObjects.Add(imageName, obj);
            Debug.Log($"[ImageTracker] Instanciado (inativo) prefab para {imageName}");
        }

        var spawned = spawnedObjects[imageName];

        // Se estiver trackeado, ativa e notifica controller para liberar f�sica
        if (isTracked)
        {
            if (!spawned.activeSelf) spawned.SetActive(true);

            var controller = spawned.GetComponentInChildren<PlayerStartController>();
            if (controller != null) controller.OnTrackingFound();
            else
            {
                // se n�o houver controller, apenas mantenha ativo
                spawned.SetActive(true);
            }
        }
        else
        {
            // n�o trackeado: deixa inativo (ou s� trava f�sica)
            var controller = spawned.GetComponentInChildren<PlayerStartController>();
            if (controller != null) controller.OnTrackingLost();
            else spawned.SetActive(false);
        }
    }

    private void Remove(ARTrackedImage trackedImage)
    {
        if (trackedImage == null) return;
        string key = string.IsNullOrEmpty(trackedImage.referenceImage.name) ? trackedImage.trackableId.ToString() : trackedImage.referenceImage.name;
        if (spawnedObjects.ContainsKey(key))
        {
            Destroy(spawnedObjects[key]);
            spawnedObjects.Remove(key);
            Debug.Log($"[ImageTracker] Removido: {key}");
        }
    }

    private void LockPhysicsRecursively(GameObject root)
    {
        // Rigidbodies
        var rbs = root.GetComponentsInChildren<Rigidbody>(true);
        foreach (var rb in rbs)
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }

        // CharacterControllers
        var ccs = root.GetComponentsInChildren<CharacterController>(true);
        foreach (var cc in ccs)
        {
            cc.enabled = false;
        }
    }
}
