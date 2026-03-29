using UnityEngine;
using UnityEngine.XR;

public class PlayerRotation : MonoBehaviour
{
    public  XRNode inputSource = XRNode.RightHand;
    public Transform rigTransform;
    public float turnSpeed = 90f;
    public float smoothTime = 0.1f;

    float targetYaw = 0f;
    float currentYaw = 0f;
    float turnVelocity = 0f;

    Vector2 inputAxis;

    private void Update()
    {
        InputDevice device = InputDevices.GetDeviceAtXRNode(inputSource);
        
        if(device.TryGetFeatureValue(CommonUsages.primary2DAxis, out inputAxis))
        {
            if (Mathf.Abs(inputAxis.x) > 0.1f)
            {
                targetYaw += inputAxis.x * turnSpeed * Time.deltaTime;
            }

            currentYaw = Mathf.SmoothDampAngle(currentYaw, targetYaw, ref turnVelocity, smoothTime);
            rigTransform.rotation = Quaternion.Euler(0f, currentYaw, 0f);
        }
    }

}
