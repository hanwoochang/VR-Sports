using UnityEngine;
using UnityEngine.SceneManagement;

public class FallZone : MonoBehaviour
{
    private BowlingGM gm;

    void Start()
    {
        gm = FindObjectOfType<BowlingGM>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            Destroy(other.gameObject);
            gm.OnBallThrown();
        }
    }
}