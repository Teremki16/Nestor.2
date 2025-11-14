using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    private int coins = 0;
    private int score = 0;
    [SerializeField] TextMeshProUGUI coinText;
    [SerializeField] TextMeshProUGUI scoreText;

    [SerializeField] GameObject panel;

    [SerializeField] TextMeshProUGUI resultText;

    private void Start()
    {
        Time.timeScale = 1f;
    }
    public void Restart ()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Exit()
    {
        Application.Quit();
    }
    public void GameOver()
    {
        panel.SetActive(true);
        Time.timeScale = 0f;
        resultText.SetText($"Socre:{score}");
    }

    public void UpdateScore(Vector3 pos)
    {
        if (score < pos.y)
        {
            score = (int)pos.y;
        }
    }

    public void AddCoin(int value)
    {
        if (value < 0)
        {
            coins += value;
        }
    }


    private void LateUpdate()
    {
        coinText.SetText(coins.ToString());
    }
}