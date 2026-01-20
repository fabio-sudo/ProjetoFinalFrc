using System.IO;
using System.Linq;
using UnityEngine;

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance { get; private set; }
    public int maxEntries = 10;

    private string filePath;
    private LeaderboardData data;

    private void Awake()
    {
        // instancia singleton
        if (Instance != null && Instance != this)
        {
            Debug.Log("[LeaderboardManager] Destroying duplicate instance.");
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // garante estar na raiz da cena
        if (transform.parent != null)
            transform.SetParent(null);

        DontDestroyOnLoad(gameObject);

        filePath = Path.Combine(Application.persistentDataPath, "leaderboard.json");
        Debug.Log($"[LeaderboardManager] Awake. leaderboard.json path: {filePath}");

        Load();
    }

    public void Load()
    {
        Debug.Log("[LeaderboardManager] Load() chamado.");

        // garante que a pasta exista
        try
        {
            string dir = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
                Debug.Log("[LeaderboardManager] Pasta criada: " + dir);
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning("[LeaderboardManager] Erro ao garantir pasta: " + ex.Message);
        }

        if (File.Exists(filePath))
        {
            try
            {
                string json = File.ReadAllText(filePath);
                data = JsonUtility.FromJson<LeaderboardData>(json) ?? new LeaderboardData();
                Debug.Log($"[LeaderboardManager] leaderboard.json carregado. Entradas: {data.entries.Count}");
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[LeaderboardManager] Falha ao carregar leaderboard.json — criando novo. Erro: " + ex.Message);
                data = new LeaderboardData();
                Save();
            }
        }
        else
        {
            Debug.Log("[LeaderboardManager] arquivo não existe. Criando novo arquivo vazio.");
            data = new LeaderboardData();
            Save(); // cria arquivo inicial
        }
    }

    public void Save()
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);

            // garante pasta antes de escrever
            string dir = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            File.WriteAllText(filePath, json);

            Debug.Log($"[LeaderboardManager] Save() OK. arquivo salvo em: {filePath} (tamanho {new FileInfo(filePath).Length} bytes)");

            // opcional: mostra um preview curto
            string preview = json.Length > 300 ? json.Substring(0, 300) + "..." : json;
            Debug.Log("[LeaderboardManager] Preview JSON: " + preview);
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning("[LeaderboardManager] Falha ao salvar leaderboard.json: " + ex.Message);
        }
    }

    public LeaderboardData GetData() => data;

    public bool IsTop10(int finalScore)
    {
        if (data == null) return true;
        if (data.entries.Count < maxEntries) return true;
        return finalScore > data.entries.Min(e => e.finalScore);
    }

    public void AddEntry(LeaderboardEntry entry)
    {
        if (data == null) data = new LeaderboardData();

        Debug.Log($"[LeaderboardManager] AddEntry chamado: {entry.playerName} - finalScore: {entry.finalScore}");

        data.entries.Add(entry);

        data.entries = data.entries
            .OrderByDescending(e => e.finalScore)
            .ThenBy(e => e.date)
            .Take(maxEntries)
            .ToList();

        Debug.Log($"[LeaderboardManager] Entradas agora: {data.entries.Count}. Salvando arquivo...");
        Save();
    }
}
