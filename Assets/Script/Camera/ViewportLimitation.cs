using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ViewportLimitation : Singleton<ViewportLimitation>
{
    [SerializeField] private CameraController cameraController;

    [SerializeField] float minHeight = 30f;
    [SerializeField] float maxHeight = 1000f;

    [SerializeField] public float maxThreshold = 30f;
    [SerializeField] public float minThreshold = 50f;
    private float a_factor;
    private float b_factor;


    protected override void Awake()
    {
        base.Awake();
        a_factor = 90f / (minThreshold - maxThreshold);
        b_factor = -(a_factor * maxThreshold);

    }



    public Vector3 MoveablePosition(Vector3 currentPosition)
    {
        Vector3 position = Vector3.zero;
        position.x = currentPosition.x;
        position.y = Mathf.Clamp(currentPosition.y, minHeight, maxHeight);
        position.z = currentPosition.z;

        return position;
    }

    //修改相机最大视角角度
    public float ChangeMaxViewAngleInLowHeight(Vector3 currentPosition)
    {
        Quaternion view = Quaternion.identity;
        if (IsInLowHeight(currentPosition))
        {
            float maxViewAngle = a_factor * currentPosition.y + b_factor;
            return Mathf.Clamp(maxViewAngle, cameraController.minViewAngle, cameraController.maxViewAngle);
        }
        return -1;
    }

    public bool IsInLowHeight(Vector3 currentPosition)
    {
        return currentPosition.y <= minThreshold && currentPosition.y >= maxThreshold;
    }



    
}
