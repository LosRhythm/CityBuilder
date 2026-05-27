using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingPlacementStrategy : IPlacementStrategy
{
    private readonly ObjectData objectData;
    private Vector3 offset;

    public BuildingPlacementStrategy(ObjectData data)
    {
        objectData = data;
        offset = OffsetCalculator.GetLeftButtomToCenterOffset(data.Size);
    }

    public bool CanPlaceAt(Vector3Int gridPosition, PlacementContext ctx)
    {
        bool notOccupied = ctx.roadData.CanPlaceObjectAt(gridPosition, objectData.Size);
        bool inBuildingArea = ctx.BuildingAreaDatabase.CanBuildAt(gridPosition + offset, objectData.Size);
        return notOccupied && inBuildingArea;
    }

    public GameObject ExecutePlace(Vector3Int gridPosition, Quaternion rotation, PlacementContext ctx)
    {
        if(!CanPlaceAt(gridPosition, ctx))
            return null;
        
        int index = ctx.objectPlacer.PlacedObject(objectData.Prefab, gridPosition, offset, rotation, ctx.structureParent);
        
        ctx.roadData.AddObjectAt(gridPosition, objectData.Size, objectData.ID, index, rotation);
        return ctx.objectPlacer.TryGetObjectAt(index);
    }
}
