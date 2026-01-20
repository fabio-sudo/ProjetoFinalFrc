using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class AsyncSceneLoader : MonoBehaviour
{
    [Header("Nomes das cenas")]
    [SerializeField] private string sceneName = "AR_Minotauro";
    [SerializeField] private string sceneNameQRCODE = "ARQrCode";

    [Header("UI de Loading")]
    [SerializeField] private GameObject loadingPanel;      // painel com barra/progress
    [SerializeField] private Slider progressBar;           // barra de progresso (opcional)
    [SerializeField] private TextMeshProUGUI txtProgress;  // texto do progresso (opcional)

    // BOTÃO 1 → abrir cena AR_Minotauro
    public void OpenSceneMinotauro()
    {
        StartCoroutine(LoadAsync(sceneName));
    }

    // BOTÃO 2 → abrir cena ARQrCode
    public void OpenSceneQrCode()
    {
        StartCoroutine(LoadAsync(sceneNameQRCODE));
    }

    // BOTÃO EXIT → fechar o app
    public void ExitApp()
    {
#if UNITY_EDITOR
        // Se estiver testando no Editor
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // No celular / build final
        Application.Quit();
#endif
    }

    private IEnumerator LoadAsync(string sceneToLoad)
    {
        if (loadingPanel != null)
            loadingPanel.SetActive(true);

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneToLoad, LoadSceneMode.Single);

        // mostrar progresso e só ativar quando terminar
        op.allowSceneActivation = false;

        while (!op.isDone)
        {
            // op.progress vai até 0.9 enquanto carrega
            float progress = Mathf.Clamp01(op.progress / 0.9f);

            if (progressBar != null)
                progressBar.value = progress;

            if (txtProgress != null)
                txtProgress.text = Mathf.RoundToInt(progress * 100f) + "%";

            // quando terminar o load (0.9), liberar a cena
            if (op.progress >= 0.9f)
            {
                if (progressBar != null) progressBar.value = 1f;
                if (txtProgress != null) txtProgress.text = "100%";

                yield return new WaitForSeconds(0.3f);

                op.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
