using UnityEngine;
using TMPro;

public class ShootingScoreManager : MonoBehaviour
{
    public static GameManager Instance;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;

    public int totalScore = 0;
    public float timer = 30;



    private void Update()
    {
        UpdateCanvas();
    }

    public void AddScore(int amount)
    {
        totalScore += amount;

        Debug.Log("누적 점수: " + totalScore);
    }
    void UpdateCanvas()
    {
        scoreText.text = "Score : " + totalScore.ToString();
        timeText.text = "Time : " + timer.ToString("F0");
    }
}

