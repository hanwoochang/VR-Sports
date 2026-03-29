using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    private bool isScored = false;
    public int score;
    public AudioSource audioSource;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger 진입: " + other.name);

        if (other.CompareTag("Ball") && !isScored)
        {
            ScoreManager.Instance.AddScore(score);
            isScored = true; // 중복 방지
            audioSource.Play();
            Debug.Log("공이 통과했어요!");
        }
        isScored = false;
    }
}

