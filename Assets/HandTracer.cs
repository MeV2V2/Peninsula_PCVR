using UnityEngine;
using UnityEngine.XR; // Required for VR

public class HandFollower : MonoBehaviour
{
    void Update()
    {
        // Find the Right Hand device
        UnityEngine.XR.InputDevice device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        // If found, copy its position and rotation to this object
        if (device.isValid)
        {
            if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.devicePosition, out Vector3 pos))
                transform.localPosition = pos;

            if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.deviceRotation, out Quaternion rot))
                transform.localRotation = rot;
        }
    }
}