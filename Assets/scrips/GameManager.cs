using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int score;
    public int money;
    public int highScore;
    public int totalCoins;
    public int collectedCoins;
    public WinMenu winMenu;

    private void Awake()
    {
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;
        Instance = this;

        LoadData();
    }

    public void AddCoin()
    {
        score += 100;
        money += 10;

        collectedCoins++;
        if (collectedCoins >= totalCoins)
        {
            winMenu.ShowWin();
        }

        if (score > highScore)
        {
            highScore = score;
        }

        SaveData();

    }

    void SaveData()
    {
        PlayerPrefs.SetInt("Money", money);
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();
    }

    void LoadData()
    {
        money = PlayerPrefs.GetInt("Money", 0);
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }
}