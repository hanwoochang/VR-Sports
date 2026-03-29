using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreAnimator : MonoBehaviour
{
    public IEnumerator AnimateScore(int from, int to, float time, TextMeshProUGUI scoreText)
    {
        float elapsed = 0f;
        while (elapsed < time)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / time);
            int currentScore = Mathf.RoundToInt(Mathf.Lerp(from, to, t));
            scoreText.text = currentScore.ToString();
            yield return null;
        }

        // 최종 점수 보정
        scoreText.text = to.ToString();
    }
}