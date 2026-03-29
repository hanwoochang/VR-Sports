using UnityEngine;

public class ShootedPin : MonoBehaviour
{
    private bool isCounted = false;
    private float fallenAngleThreshold = 45f;
    public BowlingGM bowlingGM;


    void Update()
    {
        if (!isCounted && IsFallen())
        {
            isCounted = true;

            if (bowlingGM != null)
            {
                bowlingGM.score += 1; // GameManager에 점수 추가
            }

            // 디버그 로그로 확인
            Debug.Log($"{gameObject.name} 쓰러짐 → 점수 +1");
        }
    }

    bool IsFallen()
    {    
        float angle = Vector3.Angle(transform.up, Vector3.up);
        return angle > fallenAngleThreshold;
    }
}
