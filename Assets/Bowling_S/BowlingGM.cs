using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BowlingGM : MonoBehaviour
{
    [SerializeField] private int strikeBonus = 5;   // 스트라이크 보너스 점수

    public GameObject ballPrefab;
    public Transform ballSpawnPoint;
    public GameObject pinSetPrefab;
    public TextMeshProUGUI gameInfoText;

    private int currentThrow = 0;
    private int totalThrows = 10; // 5세트 × 2회
    private bool isGameOver = false;
    public int score = 0;

    public GameObject portal;
    public GameObject player;

    void Start()
    {
        SpawnNewBall();
        SpawnPins();
        UpdateGameInfoText();
    }

    public void OnBallThrown()
    {
        if (isGameOver) return;

        int fallenPins = CountFallenPins();
        score += fallenPins;                    // 기본 점수 추가

        bool isStrike = (fallenPins == 10);
        bool isFirstThrowInSet = (currentThrow % 2 == 0);

        // ──────────────────────────────
        //  스트라이크 + 첫 투구일 때
        // ──────────────────────────────
        if (isFirstThrowInSet && isStrike)
        {
            score += strikeBonus;               // ★ 보너스 5점 추가
            currentThrow += 2;                  // 세트 종료(투구 2회 소모)
            RemoveAllPins();

            if (currentThrow < totalThrows)
            {
                SpawnPins();
                SpawnNewBall();
            }
            else
            {
                EndGame();
            }

            UpdateGameInfoText();
            return;                             // 이후 로직 스킵
        }

        // ──────────────────────────────
        //  스트라이크가 아니거나 두 번째 투구일 때
        // ──────────────────────────────
        currentThrow++;

        bool isSecondThrow = (currentThrow % 2 == 0);

        if (isSecondThrow)
        {
            RemoveAllPins();                    // 두 번째 투구 후 전체 리셋
            if (currentThrow < totalThrows)
            {
                SpawnPins();
            }
        }
        else
        {
            RemoveFallenPinsOnly();             // 첫 투구 후 쓰러진 핀만 제거
        }

        if (currentThrow < totalThrows)
        {
            SpawnNewBall();
        }
        else
        {
            EndGame();
        }

        UpdateGameInfoText();
    }

    // ──────────────────────────────
    //           헬퍼 메서드
    // ──────────────────────────────

    void SpawnNewBall()
    {
        GameObject ball = Instantiate(ballPrefab, ballSpawnPoint.position, ballSpawnPoint.rotation);
        ball.GetComponent<HittingPin>().isCollision = false;
    }

    void SpawnPins()
    {
        Instantiate(pinSetPrefab, new Vector3(0, 0, 20), Quaternion.identity);
    }

    int CountFallenPins()
    {
        int count = 0;
        foreach (var pin in GameObject.FindGameObjectsWithTag("Pin"))
        {
            if (pin.transform.up.y < 0.90f)     // 0.85 이하로 기울면 쓰러진 것으로 간주
            {
                count++;
            }
        }
        return count;
    }

    void RemoveFallenPinsOnly()
    {
        foreach (var pin in GameObject.FindGameObjectsWithTag("Pin"))
        {
            if (pin.transform.up.y < 0.90f)
            {
                Destroy(pin);
            }
        }
    }

    void RemoveAllPins()
    {
        foreach (var pin in GameObject.FindGameObjectsWithTag("Pin"))
        {
            Destroy(pin);
        }
    }

    void EndGame()
    {
        isGameOver = true;
        Debug.Log("게임 종료. 최종 점수: " + score);
        gameInfoText.text = "Score: " + score + "\nFinish!";
        portal.SetActive(true);
        player.GetComponent<PlayerMovement>().moveSpeed = 2;
        GameManager.Instance.bowlingScore = score;
    }

    void UpdateGameInfoText()
    {
        if (isGameOver) return;

        int currentSet = currentThrow / 2 + 1;
        int stageInSet = (currentThrow % 2 == 0) ? 1 : 2;

        gameInfoText.text = $"Score: {score}\nStage: {currentSet}-{stageInSet}";
    }
}
