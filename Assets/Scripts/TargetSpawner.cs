using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TargetSpawner : MonoBehaviour
{
    public GameObject[] targets; // 0: 흰, 1: 회색, 2: 검정
    public float spawnInterval = 1f;  // spawn 간격 (예: 1초마다 5개)
    public float gameDuration = 30f;
    private int startDelayTime = 2;
    private int enemyNum = 8;  //몹소환수
    bool isPlaying = false;
    public RoundManager roundManager;
    public ShootingManager shootingManager;


    void Start()
    {
        StartCoroutine(GameLoop());
    }
    private void Update()
    {
        if (isPlaying)
        {
            CountDown();
        }
    }

    IEnumerator GameLoop()
    {
        yield return new WaitForSeconds(startDelayTime);
        isPlaying = true;
        shootingManager.curTime = gameDuration;
        while (shootingManager.curTime > 0)
        {
            SpawnMultipleTargets(enemyNum);
            yield return new WaitForSeconds(spawnInterval);
        }

        yield return new WaitForSeconds(1f);
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        GameManager.Instance.shootingScore = shootingManager.curScore;
        SceneManager.LoadScene(sceneIndex + 1);
    }

    void SpawnMultipleTargets(int count)
    {
        for (int i = 0; i < count; i++)
        {
            SpawnRandomTarget();
        }
    }

    void SpawnRandomTarget()
    {
        int idx = Random.Range(0, targets.Length);
        Vector3 pos = new Vector3(Random.Range(-4.0f, 4.0f), Random.Range(1f, 2f), Random.Range(1.5f, 2.5f));
        Instantiate(targets[idx], pos, Quaternion.identity);
    }

    void CountDown()
    {
        if (shootingManager.curTime > 0)
        {
            shootingManager.curTime -= Time.deltaTime;

            if (shootingManager.curTime < 0)
            {
                shootingManager.curTime = 0;
                isPlaying = false;

            }
        }
    }
}
