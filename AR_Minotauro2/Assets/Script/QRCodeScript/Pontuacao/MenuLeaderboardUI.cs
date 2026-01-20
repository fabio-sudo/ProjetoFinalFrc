using UnityEngine;
using UnityEngine.UI;

public class MenuLeaderboardUI : MonoBehaviour
{
    [Header("Painel de Ranking")]
    public GameObject leaderboardPanel;

    [Header("Top 10")]
    public Transform top10Content;
    public GameObject rankLinePrefab;

    [Header("Botões")]
    public Button openButton;   // botão "Scores"
    public Button closeButton;  // botão "Fechar / Voltar"

    private void Awake()
    {
        // painel começa fechado
        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(false);

        if (openButton != null)
            openButton.onClick.AddListener(OpenLeaderboard);

        if (closeButton != null)
            closeButton.onClick.AddListener(CloseLeaderboard);
    }

    public void OpenLeaderboard()
    {
        Time.timeScale = 1f;

        if (leaderboardPanel == null) return;

        leaderboardPanel.SetActive(true);
        RefreshTop10();
    }


    public void CloseLeaderboard()
    {
        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(false);
    }

    private void RefreshTop10()
    {
        if (top10Content == null || rankLinePrefab == null)
            return;

        if (LeaderboardManager.Instance == null)
        {
            Debug.LogWarning("[MenuLeaderboardUI] LeaderboardManager não encontrado.");
            return;
        }

        // limpa o conteúdo
        for (int i = top10Content.childCount - 1; i >= 0; i--)
            Destroy(top10Content.GetChild(i).gameObject);

        var data = LeaderboardManager.Instance.GetData();
        if (data == null || data.entries == null) return;

        int pos = 1;
        foreach (var entry in data.entries)
        {
            GameObject line = Instantiate(rankLinePrefab, top10Content, false);
            line.name = $"RankLine_{pos}";

            RankLine rl = line.GetComponent<RankLine>();
            if (rl != null)
                rl.SetLine(pos, entry.playerName, entry.finalScore);

            pos++;
        }

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(top10Content as RectTransform);
    }
}
