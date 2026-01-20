using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;

public class SimpleGoalManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject m_GreetingPrompt;
    [SerializeField] private GameObject m_OptionsButton;
    [SerializeField] private SimpleAR simpleARScript;

    [Header("Tutorial Escanear Superficies")]
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private GameObject scanSurfacesUI;

    private Coroutine tutorialCoroutine;
    private bool surfaceDetected = false;

    void Start()
    {
        // 🔹 Garante que o AR não começa sozinho
        if (planeManager != null)
            planeManager.enabled = false;

        if (simpleARScript != null)
            simpleARScript.enabled = false;
    }

    public GameObject greetingPrompt { get => m_GreetingPrompt; set => m_GreetingPrompt = value; }
    public GameObject optionsButton { get => m_OptionsButton; set => m_OptionsButton = value; }
    public SimpleAR SimpleARScript { get => simpleARScript; set => simpleARScript = value; }

    public void CloseGreeting()
    {
        if (m_GreetingPrompt != null)
            m_GreetingPrompt.SetActive(false);

        if (m_OptionsButton != null)
            m_OptionsButton.SetActive(true);

        if (simpleARScript != null)
            simpleARScript.enabled = true;

        if (planeManager != null)
            planeManager.enabled = true;   // 🔹 Reativa o AR aqui

        // Reinicia o tutorial
        if (tutorialCoroutine != null)
            StopCoroutine(tutorialCoroutine);

        surfaceDetected = false;
        tutorialCoroutine = StartCoroutine(StartScanTutorial());
    }

    private IEnumerator StartScanTutorial()
    {
        if (scanSurfacesUI != null && planeManager != null)
        {
            scanSurfacesUI.SetActive(true);

            // Assina o evento que detecta planos
            planeManager.planesChanged += OnPlanesChanged;

            // Espera até que uma superfície seja detectada
            yield return new WaitUntil(() => surfaceDetected);

            // Desativa o tutorial
            scanSurfacesUI.SetActive(false);

            // Remove a assinatura do evento
            planeManager.planesChanged -= OnPlanesChanged;
        }
    }

    private void OnPlanesChanged(ARPlanesChangedEventArgs args)
    {
        if (args.added != null && args.added.Count > 0)
        {
            surfaceDetected = true;
        }
    }
}
