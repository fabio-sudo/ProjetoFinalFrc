using TMPro;
using UnityEngine;

public class RankLine : MonoBehaviour
{
    public TextMeshProUGUI posText;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI scoreText;

    public void SetLine(int pos, string name, int score)
    {
        if (posText != null) posText.text = pos.ToString();
        if (nameText != null) nameText.text = name;
        if (scoreText != null) scoreText.text = score.ToString();
    }
}
