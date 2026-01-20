using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using System.Collections;

public class ReturnToMenu : MonoBehaviour
{
    [SerializeField] private string menuSceneName = "ARMenu";

    private ARSession arSession;
    private ARTrackedImageManager trackedImageManager;

    private void Awake()
    {
        arSession = FindFirstObjectByType<ARSession>();
        trackedImageManager = FindFirstObjectByType<ARTrackedImageManager>();
    }

    public void GoToMenu()
    {
        StartCoroutine(ReturnRoutine());
    }

    private IEnumerator ReturnRoutine()
    {
        Time.timeScale = 1f;

        // 1️⃣ desativa rastreamento
        if (trackedImageManager != null)
            trackedImageManager.enabled = false;

        // 2️⃣ reseta sessão AR
        if (arSession != null)
            arSession.Reset();

        // 3️⃣ aguarda 1 frame (fundamental)
        yield return null;

        // 4️⃣ vai para o menu
        SceneManager.LoadScene(menuSceneName);
    }
}
