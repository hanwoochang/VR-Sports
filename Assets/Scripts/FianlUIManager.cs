using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FianlUIManager : MonoBehaviour
{
    public TextMeshProUGUI basketballScoreText;
    public TextMeshProUGUI bowlingScoreText;
    public TextMeshProUGUI shootingScoreText;
    public TextMeshProUGUI totalScoreText;
    public ScoreAnimator scoreAni;
    private int duration = 4;
    public AudioSource audioSource;


    private void Start()
    {
        GameManager.Instance.sumScore();
        StartCoroutine("ScoreAnimation");
        Invoke("LoadScores", 35f);
    }

    void LoadScores()
    {
        basketballScoreText.text =GameManager.Instance.basketballScore.ToString();
        bowlingScoreText.text = GameManager.Instance.bowlingScore.ToString();
        shootingScoreText.text = GameManager.Instance.shootingScore.ToString();
        totalScoreText.text = GameManager.Instance.finalScore.ToString();
    }

    IEnumerator ScoreAnimation()
    {
        audioSource.Play();
        StartCoroutine(scoreAni.AnimateScore(0, GameManager.Instance.basketballScore, duration, basketballScoreText));
        yield return new WaitForSeconds(4f);
        audioSource.Play();
        StartCoroutine(scoreAni.AnimateScore(0, GameManager.Instance.bowlingScore, duration, bowlingScoreText));
        yield return new WaitForSeconds(4f);
        audioSource.Play();
        StartCoroutine(scoreAni.AnimateScore(0, GameManager.Instance.shootingScore, duration, shootingScoreText));
        yield return new WaitForSeconds(4f);
        audioSource.Play();
        StartCoroutine(scoreAni.AnimateScore(0, GameManager.Instance.finalScore, duration, totalScoreText));
    }
}
