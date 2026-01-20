using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using System.Collections;

public class EndGameUIController : MonoBehaviour
{
    public static EndGameUIController Instance { get; private set; }

    [Header("Elementos UI")]
    public GameObject endPanel; // painel principal (desativado no Start)
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI infoText;
    public Transform top10Content; // Content do ScrollView
    public GameObject rankLinePrefab; // prefab com RankLine.cs

    public TMP_InputField nameInput;
    public Button saveButton;
    public Button continueButton;

    [Header("Referências extras")]
    public FinishTrigger finishTrigger; // para chamar SpawnTop10ExtraEffects depois do save (pode ser null)

    private int lastFinalScore;
    private int lastScore;
    private int lastCoins;


    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (endPanel != null) endPanel.SetActive(false);

        if (saveButton != null) saveButton.onClick.AddListener(OnSaveClicked);
        if (continueButton != null) continueButton.onClick.AddListener(OnContinueClicked);


    }

    public void ShowEndScreen(int finalScore, int score, int coins)
    {
        lastFinalScore = finalScore;
        lastScore = score;
        lastCoins = coins;

        if (endPanel != null) endPanel.SetActive(true);
        if (finalScoreText != null) finalScoreText.text = $"Final Score: {finalScore}";
        if (infoText != null) infoText.text = $"Score: {score}  •  Coins: {coins}";

        bool isTop = LeaderboardManager.Instance != null && LeaderboardManager.Instance.IsTop10(finalScore);

        if (nameInput != null) nameInput.gameObject.SetActive(isTop);
        if (saveButton != null) saveButton.gameObject.SetActive(isTop);

        if (!isTop && nameInput != null) nameInput.text = "";

        RefreshTop10();
    }

    
    private void RefreshTop10()
    {
        Debug.Log("[EndGameUI] RefreshTop10() robust start.");

        if (top10Content == null)
        {
            Debug.LogWarning("[EndGameUI] top10Content is NULL");
            return;
        }
        if (rankLinePrefab == null)
        {
            Debug.LogWarning("[EndGameUI] rankLinePrefab is NULL");
            return;
        }
        if (LeaderboardManager.Instance == null)
        {
            Debug.LogWarning("[EndGameUI] LeaderboardManager INSTANCE is NULL");
            return;
        }

        // limpa content
        for (int i = top10Content.childCount - 1; i >= 0; i--)
            DestroyImmediate(top10Content.GetChild(i).gameObject);

        var data = LeaderboardManager.Instance.GetData();
        if (data == null) data = new LeaderboardData();

        int pos = 1;
        foreach (var entry in data.entries)
        {
            // instancia prefab
            GameObject lineObj = Instantiate(rankLinePrefab);
            lineObj.name = $"RankLine_{pos}";

            // Garante que seja UI: set parent com worldPositionStays = false
            lineObj.transform.SetParent(top10Content, false);

            // Força localScale e rotação corretas
            lineObj.transform.localScale = Vector3.one;
            lineObj.transform.localRotation = Quaternion.identity;

            // RectTransform fix: ancorar full width e pos Y 0 (o layout group irá empilhar)
            RectTransform rt = lineObj.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(0.5f, 1f);
                rt.anchoredPosition = Vector2.zero;
                // garantir tamanho decente: width será controlado pelo layout; set preferred height via LayoutElement
            }

            // adiciona LayoutElement se não tiver e define preferredHeight para ser consistente
            var le = lineObj.GetComponent<LayoutElement>();
            if (le == null) le = lineObj.AddComponent<LayoutElement>();
            le.preferredHeight = 48f;
            le.flexibleWidth = 1f;

            // Se não tiver background, adiciona uma Image temporária para visualização
            var img = lineObj.GetComponent<UnityEngine.UI.Image>();
            if (img == null)
            {
                img = lineObj.AddComponent<UnityEngine.UI.Image>();
                img.color = new Color(1f, 1f, 1f, 0.05f); // leve fundo translúcido
            }
            else
            {
                // se já tem imagem, apenas altera cor temporariamente
                img.color = new Color(img.color.r, img.color.g, img.color.b, 0.05f);
            }

            // preencher textos via componente RankLine
            RankLine rl = lineObj.GetComponent<RankLine>();
            if (rl != null)
            {
                rl.SetLine(pos, entry.playerName, entry.finalScore);
            }
            else
            {
                Debug.LogWarning("[EndGameUI] prefab não tem RankLine componente!");
            }

            Debug.Log($"[EndGameUI] Instanciado {lineObj.name} -> pos {pos}, name '{entry.playerName}', score {entry.finalScore}");
            pos++;
        }

        // Força o rebuild do layout imediatamente
        Canvas.ForceUpdateCanvases();
        RectTransform contentRect = top10Content as RectTransform;
        if (contentRect != null)
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(contentRect);

        // DEBUG: lista filhos e textos
        for (int i = 0; i < top10Content.childCount; i++)
        {
            var child = top10Content.GetChild(i);
            var rl = child.GetComponent<RankLine>();
            if (rl != null)
                Debug.Log($"[EndGameUI DEBUG] Child {i}: name={child.name} pos='{rl.posText?.text}' name='{rl.nameText?.text}' score='{rl.scoreText?.text}'");
        }

        Debug.Log("[EndGameUI] RefreshTop10() robust end.");
    }


    private void OnSaveClicked()
    {
        string name = "Anon";
        if (nameInput != null)
        {
            string tmp = nameInput.text.Trim();
            if (!string.IsNullOrEmpty(tmp)) name = tmp.Length > 12 ? tmp.Substring(0, 12) : tmp;
        }

        LeaderboardEntry entry = new LeaderboardEntry()
        {
            playerName = name,
            finalScore = lastFinalScore,
            score = lastScore,
            coins = lastCoins,
            date = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
        };

        if (LeaderboardManager.Instance != null)
            LeaderboardManager.Instance.AddEntry(entry);

        // atualiza UI
        if (nameInput != null) nameInput.gameObject.SetActive(false);
        if (saveButton != null) saveButton.gameObject.SetActive(false);

        RefreshTop10();

        // se quiser efeito extra (confete) após salvar o nome
        if (finishTrigger != null)
            finishTrigger.SpawnTop10ExtraEffects();

        // ✅ RESET AR + MENU
        StartCoroutine(ResetARAndGoMenu());
    }

    private void OnContinueClicked()
    {
        // exemplo: voltar ao menu
        Time.timeScale = 1f;
        //UnityEngine.SceneManagement.SceneManager.LoadScene("ARMenu");
        // ✅ RESET AR + MENU
        StartCoroutine(ResetARAndGoMenu());

    }

    private IEnumerator ResetARAndGoMenu()
    {
        Time.timeScale = 1f;

        ARSession arSession = FindFirstObjectByType<ARSession>();
        ARTrackedImageManager trackedImageManager = FindFirstObjectByType<ARTrackedImageManager>();

        // desativa tracking de imagem
        if (trackedImageManager != null)
            trackedImageManager.enabled = false;

        // reseta sessão AR
        if (arSession != null)
            arSession.Reset();

        // frame obrigatório para garantir reset real
        yield return null;

        UnityEngine.SceneManagement.SceneManager.LoadScene("ARMenu");
    }

}
