using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StaminaBar : MonoBehaviour
{
    [Header("UI")]
    public Image fill;               // barra (Image Type = Filled)
    public TextMeshProUGUI percent;  // texto %

    [Header("Valores")]
    public float max = 100f;
    public float current = 100f;

    [Header("Drenagem")]
    public float drainSpeed = 1f;
    private bool draining = false;

    void Start()
    {
        current = max;
        UpdateUI();
    }

    void Update()
    {
        if (draining)
        {
            current -= drainSpeed * Time.deltaTime;
            current = Mathf.Clamp(current, 0, max);
            UpdateUI();

            // 🔥 SE ESTAMINA CHEGAR A ZERO → GAME OVER
            if (current <= 0)
            {
                if (GameManager.Instance != null)
                    GameManager.Instance.GameOver();
            }
        }
    }

    // --------- CONTROLES PÚBLICOS ---------

    public void StartDrain() => draining = true;
    public void StopDrain() => draining = false;

    public void AddStamina(float amount)
    {
        current = Mathf.Clamp(current + amount, 0, max);
        UpdateUI();

        // 🔥 TAMBÉM TRATA O CASO DE ITENS QUE DIMINUEM ESTAMINA
        if (current <= 0)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.GameOver();
        }
    }

    private void UpdateUI()
    {
        if (fill != null)
            fill.fillAmount = current / max;

        if (percent != null)
        {
            float pct = (current / max) * 100f;
            percent.text = Mathf.CeilToInt(pct) + "%";
        }
    }
}
