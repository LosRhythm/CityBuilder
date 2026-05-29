using UnityEngine;

public class RoadInfo : MonoBehaviour
{
    public RoadType roadType;
    public Vector3 roadPosition;
    public RoadDirection roadDirection;
    public Quaternion roadRotation;
    public int surroundingRoadCount = 0;
}
