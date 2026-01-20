using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOver : MonoBehaviour
{
    [Header("Cena do Menu")]
    [SerializeField] private string menuSceneName = "ARMenu";

    [Header("Joystick da Cena (arraste no Inspector)")]
    [SerializeField] private GameObject joystick;

    private LTDescr restartAnimation;
    private RectTransform rectTransform;
    private TextMeshProUGUI textTMP;
    private Vector3 originalTextScale;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        textTMP = GetComponentInChildren<TextMeshProUGUI>();

        if (textTMP != null)
            originalTextScale = textTMP.transform.localScale;

        if (joystick == null)
            joystick = GameObject.Find("Joystick"); // opcional, só se você não arrastar no Inspector
    }

    private void OnEnable()
    {
        // 1) Desativa joystick (UI input)
        if (joystick != null)
            joystick.SetActive(false);

        // 2) Delegar o resto para o GameManager (evita lógica duplicada)
        if (GameManager.Instance != null)
        {
            // Se o GameManager ainda não estiver em GameOver, chama o método
            // (GameManager já faz Time.timeScale = 0, ativa o painel, desativa o player etc.)
            GameManager.Instance.GameOver();
        }
        else
        {
            // fallback: se não existir GameManager, podemos pelo menos parar o tempo localmente
            Time.timeScale = 0f;
        }

        // 3) Animação do painel (garante que a animação ignore o timeScale)
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = new Vector2(0, 800f);

            rectTransform.LeanMoveY(0f, 0.8f)
                         .setEaseOutBack()
                         .setIgnoreTimeScale(true);
        }

        if (textTMP != null)
        {
            textTMP.transform.localScale = originalTextScale;

            restartAnimation = textTMP.transform
                .LeanScale(originalTextScale * 1.2f, 1.0f)
                .setEaseInOutQuad()
                .setLoopPingPong(3)
                .setIgnoreTimeScale(true);

            restartAnimation.resume();
        }
    }

    private void KillTweens()
    {
        if (restartAnimation != null)
        {
            LeanTween.cancel(restartAnimation.uniqueId);
            restartAnimation = null;
        }

        LeanTween.cancel(gameObject);
        foreach (Transform child in transform)
            LeanTween.cancel(child.gameObject);
    }

    // Botão para voltar ao menu (chamado pelo OnClick do botão)
    public void GoToMenu()
    {
        // volta o tempo antes de trocar de cena
        Time.timeScale = 1f;

        // Cancela tweens
        LeanTween.cancelAll();
        KillTweens();

        // reativa joystick (caso o menu ainda precise dele)
        if (joystick != null)
            joystick.SetActive(true);

        // Se existir GameManager, pode usar o método de saída que já tem
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ExitToMenu(menuSceneName);
            return;
        }

        // fallback
        SceneManager.LoadScene(menuSceneName);
    }

    // Botão para sair do app
    public void ExitApp()
    {
        Time.timeScale = 1f;
        LeanTween.cancelAll();
        KillTweens();

        if (joystick != null)
            joystick.SetActive(true);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
