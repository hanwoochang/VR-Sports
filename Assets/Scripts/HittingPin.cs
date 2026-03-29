using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HittingPin : MonoBehaviour
{
    GameObject audioManager;
    public bool isCollision = false;
    private void Start()
    {
        audioManager = GameObject.Find("AudioManager");
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Pin") && isCollision == false)
        {
            audioManager.GetComponent<AudioSource>().Play();
            isCollision = true;
        }
        
    }
}
