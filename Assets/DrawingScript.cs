using UnityEngine;
using UnityEngine.InputSystem; // For Mouse
using UnityEngine.XR;          // For VR Hands
using System.Collections.Generic;

public class SimpleDrawer : MonoBehaviour
{
    public GameObject linePrefab; 
    private LineRenderer currentLine;
    private int pointCount = 0;
    
    [Header("Settings")]
    public bool isMouse = false; 
    public Transform handTip; 

    void Update()
    {
        bool isDrawing = false;
        Vector3 drawPosition = Vector3.zero;

        // --- 1. PC Mouse Logic ---
        if (isMouse)
        {
            if (Mouse.current == null) return;
            if (Mouse.current.leftButton.wasPressedThisFrame) StartLine();
            if (Mouse.current.leftButton.wasReleasedThisFrame) StopLine();
            
            if (Mouse.current.leftButton.isPressed)
            {
                isDrawing = true;
                Vector2 mousePos = Mouse.current.position.ReadValue();
                Ray ray = Camera.main.ScreenPointToRay(mousePos);
                drawPosition = ray.GetPoint(1.0f); 
            }
        }
        // --- 2. VR Hand Logic ---
        else 
        {
            // FIX 1: We explicitly say "UnityEngine.XR.InputDevice" here
            UnityEngine.XR.InputDevice device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            
            if (device.isValid)
            {
                // FIX 2: We explicitly say "UnityEngine.XR.CommonUsages" here
                bool hasPinch = device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.trigger, out float pinchStrength);
                
                if (hasPinch && pinchStrength > 0.8f)
                {
                    if (currentLine == null) StartLine();
                    isDrawing = true;
                    
                    if (handTip != null) 
                        drawPosition = handTip.position;
                    else
                        drawPosition = transform.position; 
                }
                else
                {
                    if (currentLine != null) StopLine();
                }
            }
        }

        if (isDrawing && currentLine != null)
        {
            AddPoint(drawPosition);
        }
    }

    void StartLine()
    {
        GameObject go = Instantiate(linePrefab);
        currentLine = go.GetComponent<LineRenderer>();
        pointCount = 0;
    }

    void StopLine()
    {
        currentLine = null;
    }

    void AddPoint(Vector3 position)
    {
        if (pointCount > 0 && Vector3.Distance(currentLine.GetPosition(pointCount - 1), position) < 0.01f)
            return;

        pointCount++;
        currentLine.positionCount = pointCount;
        currentLine.SetPosition(pointCount - 1, position);
    }
}