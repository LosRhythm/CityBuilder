using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlacementData
{
    public List<Vector3Int> OccupiedPositions;
    public int ID { get; private set; }
    public int PlacedObjectIndex { get; set; }
    public Quaternion Rotation { get; private set; }

    public PlacementData(List<Vector3Int> occupiedPositions, int id, int placedObjectIndex, Quaternion rotation)
    {
        OccupiedPositions = occupiedPositions;
        ID = id;
        PlacedObjectIndex = placedObjectIndex;
        Rotation = rotation;
    }

}
