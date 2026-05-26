using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class RoadInfoDatabase
{
    public static Dictionary<Vector3, RoadInfo> roadInfoList = new Dictionary<Vector3, RoadInfo>();


    public static void AddRoadInfo(RoadInfo roadInfo)
    {
        roadInfoList.Add(roadInfo.roadPosition, roadInfo);
    }

    public static void RemoveRoadInfo(Vector3 roadPosition)
    {
        roadInfoList.Remove(roadPosition);
    }

    public static RoadInfo GetRoadInfo(Vector3 roadPosition)
    {
        return roadInfoList[roadPosition];
    }

    public static bool ContainsRoadInfo(Vector3 roadPosition)
    {
        return roadInfoList.ContainsKey(roadPosition);
    }

    public static void ModifyRoadInfo(RoadInfo roadInfo)
    {
        roadInfoList[roadInfo.roadPosition] = roadInfo;
    }

}
