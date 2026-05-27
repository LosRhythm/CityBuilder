using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoadPlacementStrategy : IPlacementStrategy
{
    private readonly ObjectData objectData;
    private Vector3 offset;

    public RoadPlacementStrategy(ObjectData data)
    {
        objectData = data;
        offset = OffsetCalculator.GetLeftButtomToCenterOffset(data.Size);
    }

    public bool CanPlaceAt(Vector3Int gridPosition, PlacementContext ctx)
    {
        return ctx.roadData.CanPlaceObjectAt(gridPosition, objectData.Size);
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
