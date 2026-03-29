using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private InputActionReference leftGripButton;
    [SerializeField] private InputActionReference rightGripbutton;
    public TalkManager talkManager;

    void OnEnable() {
        leftGripButton.action.Enable();
        rightGripbutton.action.Enable();

    } 
    void OnDisable()
    {
        leftGripButton.action.Disable();
        rightGripbutton.action.Disable();
    }


    void Update()
    {
        if (rightGripbutton.action.WasPressedThisFrame())
        {
            Debug.Log(" 오른손 버튼 눌림 (XR Input System)");
            talkManager.PlayTalk();
            // 원하는 동작 실행
        }
        else if (leftGripButton.action.WasPressedThisFrame())
        {
            Debug.Log(" 왼손 버튼 눌림 (XR Input System)");
            talkManager.BackTalk();
            // 원하는 동작 실행
        }
    }
}