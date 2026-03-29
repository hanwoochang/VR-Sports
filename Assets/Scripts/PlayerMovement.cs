using UnityEngine;
using UnityEngine.XR;
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 2.0f;
    public XRNode inputSource = XRNode.LeftHand;

    private Vector2 inputAxis;
    private CharacterController characterController;
    private Transform xrCamera;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        xrCamera = Camera.main.transform;
    }

    void Update()
    {
        InputDevice device = InputDevices.GetDeviceAtXRNode(inputSource);
        if (device.TryGetFeatureValue(CommonUsages.primary2DAxis, out inputAxis))
        {
            Vector3 direction = new Vector3(inputAxis.x, 0, inputAxis.y);

            // 카메라 방향 기준 이동
            Vector3 headYaw = new Vector3(xrCamera.forward.x, 0, xrCamera.forward.z).normalized;
            Quaternion headRotation = Quaternion.LookRotation(headYaw);
            Vector3 move = headRotation * direction;

            characterController.Move(move * moveSpeed * Time.deltaTime);
        }
    }
}
