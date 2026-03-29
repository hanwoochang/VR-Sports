using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionCube : MonoBehaviour
{
    public Vector3 puzzlePos;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Cube"))
        {
            other.transform.position = puzzlePos;
            other.transform.GetComponent<Collider>().enabled= false;
            other.transform.GetComponent<Rigidbody>().useGravity = false;
            Debug.Log("Ãæµ¹");

        }
        
    }
}
