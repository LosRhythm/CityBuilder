using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlacementState : IBuildingState
{
    private readonly ObjectData objectData;
    private readonly IPlacementStrategy strategy;
    private readonly PlacementContext ctx;
    private readonly PreviewSystem previewSystem;

    public PlacementState(ObjectData objectData,
                          PlacementContext cxt,
                          Quaternion rotation)
    {
        this.objectData = objectData;
        this.ctx = cxt;
        previewSystem = cxt.previewSystem;

        // 关键：根据 ObjectType 选择策略，只做一次分发
        strategy = CreateStrategy(objectData);

        previewSystem.StartShowingPlacementPreview(objectData.Prefab,
                                                   objectData.Size,
                                                   rotation);
    }

    private static IPlacementStrategy CreateStrategy(ObjectData data)
    {
        return data.Type switch
        {
            ObjectType.Road => new RoadPlacementStrategy(data),
            ObjectType.Building => new BuildingPlacementStrategy(data),
            _ => throw new System.Exception($"Unknown ObjectType {data.Type}"),
        };

    }

    public void UpdateState(Vector3Int gridPositon, Quaternion rotation)
    {
        bool valid = strategy.CanPlaceAt(gridPositon, ctx);
        previewSystem.UpdatePreviewPosition(ctx.grid.CellToLocal(gridPositon),
                                            OffsetCalculator.GetLeftButtomToCenterOffset(objectData.Size),
                                            valid);
        previewSystem.UpdatePreviewRotation(rotation);
    }

    public GameObject OnAction(Vector3Int gridPosition, Quaternion rotation, Transform structureParent)
    {
        var result = strategy.ExecutePlace(gridPosition, rotation, ctx);
        previewSystem.UpdatePreviewPosition(ctx.grid.CellToLocal(gridPosition),
                                            OffsetCalculator.GetLeftButtomToCenterOffset(objectData.Size),
                                            false);
        previewSystem.UpdatePreviewRotation(rotation);
        return result;
    }

    public void EndState() => previewSystem.StopShowingPlacementPreview();

}
