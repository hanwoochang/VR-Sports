using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int finalScore = 0;
    public int basketballScore = 0;
    public int bowlingScore = 0;
    public int shootingScore = 0;
    void Awake()
    {
        // 싱글턴 패턴: instance가 비어 있으면 이 객체로 설정
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject); // 중복 제거

        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        sumScore();
    }
    public void sumScore()
    {
        finalScore = basketballScore + bowlingScore + shootingScore;
    }
}

