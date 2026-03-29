using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ShootingManager : MonoBehaviour
{
    public static ShootingManager Instance;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timeText;
    public int curScore = 0;
    public float curTime;


    void Awake()
    {
        // 싱글턴 패턴: instance가 비어 있으면 이 객체로 설정
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject); // 중복 제거
    }

    private void Update()
    {
        UpdateCanvas();
    } 
    void UpdateCanvas()
    {
        scoreText.text = "Score : " + curScore.ToString();
        timeText.text = "Time : " + curTime.ToString("F0");
    }
}
