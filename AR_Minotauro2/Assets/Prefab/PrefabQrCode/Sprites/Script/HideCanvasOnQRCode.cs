using UnityEngine;
using UnityEngine.XR.ARFoundation;

[RequireComponent(typeof(ARTrackedImageManager))]
public class HideCanvasOnQRCode : MonoBehaviour
{
    [Header("Canvas que será ocultado")]
    public GameObject tutorialCanvas;

    private ARTrackedImageManager imageManager;
    private bool alreadyHidden = false;

    void Awake()
    {
        imageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        imageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        imageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        // Quando detectar qualquer QR
        if (alreadyHidden) return;

        if (args.added.Count > 0)
        {
            HideTutorial();
        }
    }

    void HideTutorial()
    {
        if (tutorialCanvas != null)
        {
            tutorialCanvas.SetActive(false);
            alreadyHidden = true;
        }
    }
}
