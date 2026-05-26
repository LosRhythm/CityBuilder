using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemovingState : IBuildingState
{
    private int gameObjectIndex = -1;
    Grid grid;
    PreviewSystem previewSystem;
    GridData roadData;
    ObjectPlacer objectPlacer;

    public RemovingState(Grid grid,
                         PreviewSystem previewSystem,
                         GridData roadData,
                         ObjectPlacer objectPlacer)
    {
        this.grid = grid;
        this.previewSystem = previewSystem;
        this.roadData = roadData;
        this.objectPlacer = objectPlacer;

        previewSystem.StartShowingRemovePreview();
    }

    public void EndState()
    {
        previewSystem.StopShowingPlacementPreview();
    }

    public GameObject OnAction(Vector3Int gridPosition, Quaternion rotation, Transform structureTransform)
    {
        GameObject objectToRemove = null;
        GridData selectedData = null;
        if (roadData.CanPlaceObjectAt(gridPosition, Vector2Int.one) == false)
        {
            selectedData = roadData;
        }

        if (selectedData == null)
        {
            // No object at this position
            return null;
        }
        else
        {
            gameObjectIndex = selectedData.GetRepresentationIndex(gridPosition);
            if (gameObjectIndex == -1)
            {
                return null;
            }

            if (selectedData != null)
            {
                objectToRemove = objectPlacer.TryGetObjectAt(gameObjectIndex);
                selectedData.RemoveObjectAt(gridPosition, gameObjectIndex);
            }
            if (objectPlacer.GetObjectCount() > 0)
            {
                objectPlacer.RemoveObjectAt(gameObjectIndex);
            }
        }
        Vector3 cellPosition = grid.CellToWorld(gridPosition);
        previewSystem.UpdatePreviewPosition(cellPosition, Vector3.zero, CheckIfSelectionIsValid(gridPosition));

        return objectToRemove;
    }



    private bool CheckIfSelectionIsValid(Vector3Int gridPosition)
    {
        return !roadData.CanPlaceObjectAt(gridPosition, Vector2Int.one);
    }

    public void UpdateState(Vector3Int gridPosition, Quaternion rotation)
    {
        bool validity = CheckIfSelectionIsValid(gridPosition);
        previewSystem.UpdatePreviewPosition(gridPosition, Vector3.zero, validity);
    }

    private Vector3 CalculateOffset(Vector2Int objectSize)
    {
        Vector3 offset = new Vector3(objectSize.x * 0.5f, 0, objectSize.y * 0.5f);
        return offset;
    }

}
