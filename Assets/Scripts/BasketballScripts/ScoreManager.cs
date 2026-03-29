using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance; // 싱글턴 인스턴스
    public BasketballManager basketballManager;
    public int score = 0; // 현재 점수
    

    void Awake()
    {
        // 싱글턴 패턴: instance가 비어 있으면 이 객체로 설정
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject); // 중복 제거
    }

    public void AddScore(int amount)
    {
        Debug.Log("점수획득" + amount);
        score += amount;
        basketballManager.UpdateScoreUI();
    }
}

