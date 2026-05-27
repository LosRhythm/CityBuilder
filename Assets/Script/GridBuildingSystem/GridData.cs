using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridData
{
    public Dictionary<Vector3Int, PlacementData> placementObjects = new();

    public void AddObjectAt(Vector3Int gridPosition, Vector2Int objectSize, int ID, int PlacedObjectIndex, Quaternion rotation)
    {
        List<Vector3Int> positionToOccupied = CalculateOccupiedPositions(gridPosition, objectSize);
        PlacementData data = new PlacementData(positionToOccupied, ID, PlacedObjectIndex, rotation);
        foreach(Vector3Int pos in positionToOccupied)
        {
            if(placementObjects.ContainsKey(pos))
            {
                Debug.LogError("Object at position " + pos + " is already occupied");
                return;
            }
            placementObjects.Add(pos, data);
        }
    }

    private List<Vector3Int> CalculateOccupiedPositions(Vector3Int gridPosition, Vector2Int objectSize)
    {
        List<Vector3Int> returnVal = new();
        for(int x = 0; x < objectSize.x; x++)
        {
            for(int y = 0; y < objectSize.y; y++)
            {
                returnVal.Add(gridPosition + new Vector3Int(x, 0, y));
            }
        }
        return returnVal;
    }

    public bool CanPlaceObjectAt(Vector3Int gridPosition, Vector2Int objectSize)
    {
        List<Vector3Int> positionToOccupied = CalculateOccupiedPositions(gridPosition, objectSize);
        foreach(Vector3Int pos in positionToOccupied)
        {
            if(placementObjects.ContainsKey(pos))
            {
                return false;
            }
        }
        return true;
    }

    public int GetRepresentationIndex(Vector3Int gridPosition)
    {
        if(placementObjects.ContainsKey(gridPosition) == false)
        {
            return -1;
        }
        return placementObjects[gridPosition].PlacedObjectIndex;
    }

    public void RemoveObjectAt(Vector3Int gridPosition, int removedIndex)
    {
        if (!placementObjects.ContainsKey(gridPosition))
            return;
        
        List<Vector3Int> occupiedPositions = placementObjects[gridPosition].OccupiedPositions;
        
        foreach(var pos in occupiedPositions)
        {
            placementObjects.Remove(pos);
        }
        
        foreach (var kvp in placementObjects)
        {
            if (kvp.Value.PlacedObjectIndex > removedIndex)
            {
                kvp.Value.PlacedObjectIndex--;
            }
        }
    }

}
