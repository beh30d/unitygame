using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI highScoreText;

    void Update()
    {
        scoreText.text = "Score: " + GameManager.Instance.score;
        moneyText.text = "Money: " + GameManager.Instance.money;
        highScoreText.text = "High Score: " + GameManager.Instance.highScore;
    }
}