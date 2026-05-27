using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class OffsetCalculator
{
    //计算左下角到中心的偏移量
    public static Vector3 GetLeftButtomToCenterOffset(Vector2Int objectSize)
    {
        return new Vector3(objectSize.x * 0.5f, 0 , objectSize.y * 0.5f);
    }

    //计算中心到左下角的偏移量
    public static Vector3 GetCenterToLeftButtomOffset(Vector2Int objectSize)
    {
        return new Vector3(-objectSize.x * 0.5f, 0 , -objectSize.y * 0.5f);
    }
}
