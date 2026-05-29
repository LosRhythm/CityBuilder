
using UnityEngine;

[System.Serializable]
public class AreaOffsetRule
{
    [Tooltip("相对于道路位置的偏移方向")]
    public Vector3 direction = Vector3.forward;

    [Tooltip("相对于道路位置的偏移距离")]
    public int cellCount = 2;
}
