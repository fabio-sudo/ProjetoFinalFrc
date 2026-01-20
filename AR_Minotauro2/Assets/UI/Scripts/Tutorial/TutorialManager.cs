using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using System.Collections;

public class TutorialManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject scanSurfacesUI;
    [SerializeField] private GameObject moveObjectUI;
    [SerializeField] private GameObject rotateObjectUI;
    [SerializeField] private GameObject scaleObjectUI;

    [Header("AR Components")]
    [SerializeField] private ARPlaneManager planeManager;

    private bool tutorialRunning = false;
    private Coroutine tutorialRoutine;

    private void OnEnable()
    {
        if (planeManager != null)
            planeManager.planesChanged += OnPlanesChanged;
    }

    private void OnDisable()
    {
        if (planeManager != null)
            planeManager.planesChanged -= OnPlanesChanged;
    }

    /// <summary>
    /// Chamado pelo botão Tutorial
    /// </summary>
    public void ToggleTutorial()
    {
        if (tutorialRunning)
        {
            // Se já estiver rodando → para e reseta
            StopTutorial();
        }
        else
        {
            // Se não estiver rodando → inicia
            tutorialRoutine = StartCoroutine(RunTutorialSequence());
        }
    }

    private void StopTutorial()
    {
        if (tutorialRoutine != null)
            StopCoroutine(tutorialRoutine);

        ResetTutorial();
        tutorialRunning = false;
    }

    private void ResetTutorial()
    {
        scanSurfacesUI.SetActive(false);
        moveObjectUI.SetActive(false);
        rotateObjectUI.SetActive(false);
        scaleObjectUI.SetActive(false);
    }

    private IEnumerator RunTutorialSequence()
    {
        tutorialRunning = true;
        ResetTutorial();

        // 1 - Mostrar ScanSurface somente se não houver superfícies detectadas
        if (planeManager.trackables.count == 0)
        {
            scanSurfacesUI.SetActive(true);
            yield return new WaitUntil(() => planeManager.trackables.count > 0);
            scanSurfacesUI.SetActive(false);
        }

        // 2 - Mostrar mover objeto
        moveObjectUI.SetActive(true);
        yield return new WaitForSeconds(4f);
        moveObjectUI.SetActive(false);

        // 3 - Mostrar rotacionar objeto
        rotateObjectUI.SetActive(true);
        yield return new WaitForSeconds(4f);
        rotateObjectUI.SetActive(false);

        // 4 - Mostrar escalar objeto
        scaleObjectUI.SetActive(true);
        yield return new WaitForSeconds(4f);
        scaleObjectUI.SetActive(false);

        tutorialRunning = false;
    }

    // Ainda deixei para reforçar: se o usuário já tiver superfície,
    // o ScanSurfaces pula automático
    private void OnPlanesChanged(ARPlanesChangedEventArgs args)
    {
        if (tutorialRunning && scanSurfacesUI.activeSelf && planeManager.trackables.count > 0)
        {
            scanSurfacesUI.SetActive(false);
        }
    }
}
