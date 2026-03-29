using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoundManager : MonoBehaviour
{
    int sceneIndex;
    private void OnTriggerEnter(Collider other)
    {
        sceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (other.transform.CompareTag("Player"))
        {
            SceneManager.LoadScene(sceneIndex + 1);
        }
    }
}
