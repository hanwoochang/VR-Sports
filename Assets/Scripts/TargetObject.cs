using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TargetObject : XRBaseInteractable
{
    public int point = 1;
    private float durTime = 1f;
    private ShootingManager shootingManager;
    private TargetSpawner targetSpanwer;
    private GameObject audioManager;

    private void Start()
    {
        targetSpanwer = FindObjectOfType<TargetSpawner>();
        shootingManager = FindObjectOfType<ShootingManager>();
        audioManager = GameObject.Find("AudioManager");
        DestroyObject(gameObject, durTime);
    }
    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        shootingManager.curScore += point;
        audioManager.GetComponent<AudioSource>().Play();
        Destroy(gameObject);
    }

    void DestroyObject(GameObject obj, float time)
    {      
        Destroy(obj, time);
    }
}