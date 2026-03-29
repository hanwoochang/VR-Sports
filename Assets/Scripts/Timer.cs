using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Timer : MonoBehaviour
{
    bool isPlaying = true;
    public float curTime;
    float timeLimit = 60;

    private void Start()
    {
        curTime = timeLimit;
    }
    public void CountDown()
    {
        if (curTime > 0)
        {
            curTime -= Time.deltaTime;

            if (curTime < 0)
            {
                curTime = 0;
                isPlaying = false;
            }
        }
    }
}
