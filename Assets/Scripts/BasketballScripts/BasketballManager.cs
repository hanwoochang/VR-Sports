using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BasketballManager : MonoBehaviour
{
    public Timer timer;
    public GameObject[] backGround;
    public GameObject portal;
    public Text[] scoreText; // UI 텍스트 (UnityEngine.UI 필요)
    public Text timerText;


    private void Update()
    {
        if (timer.curTime <= 0)
        {
            timer.curTime = 0;
            GameOver();
        }
        updateTimerUI();
        timer.CountDown();
    }

    void GameOver()
    {
        for (int i = 0; i < backGround.Length; i++)
        {
            backGround[i].SetActive(false);
        }
        portal.SetActive(true);
        GameManager.Instance.basketballScore = ScoreManager.Instance.score;
}

    public void UpdateScoreUI()
    {
        if (scoreText != null)
        {

            for (int i = 0; i < scoreText.Length; i++)
            {
                scoreText[i].text = "Score : " + ScoreManager.Instance.score.ToString();
            }

        }
    }

    public void updateTimerUI()
    {
        timerText.text = "Time : " + timer.curTime.ToString("F0");
    }
}
