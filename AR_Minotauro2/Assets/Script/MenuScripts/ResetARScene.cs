using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using System.Collections;

public class ResetARScene : MonoBehaviour
{
    [Header("Canvas de Tutorial (opcional)")]
    public GameObject tutorialCanvas;

    private ARSession arSession;
    private ARTrackedImageManager trackedImageManager;

    private void Awake()
    {
        // 🔎 encontra automaticamente na cena
        arSession = FindFirstObjectByType<ARSession>();
        trackedImageManager = FindFirstObjectByType<ARTrackedImageManager>();
    }

    public void ResetScene()
    {
        StartCoroutine(ResetRoutine());
    }

    private IEnumerator ResetRoutine()
    {
        // volta o tempo (segurança)
        Time.timeScale = 1f;

        // 1️⃣ desativa rastreamento
        if (trackedImageManager != null)
            trackedImageManager.enabled = false;

        // 2️⃣ reseta AR Session
        if (arSession != null)
            arSession.Reset();

        // 3️⃣ reativa tutorial
        if (tutorialCanvas != null)
            tutorialCanvas.SetActive(true);

        // aguarda 1 frame
        yield return null;

#if UNITY_EDITOR
        // evita erro chato do Inspector
        UnityEditor.Selection.activeObject = null;
#endif

        // 4️⃣ recarrega a cena do zero
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
