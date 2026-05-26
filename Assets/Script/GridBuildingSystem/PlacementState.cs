using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlacementState : IBuildingState
{
    private int selectedObjectIndex = -1;
    int ID;
    Grid grid;
    PreviewSystem previewSystem;
    ObjectDatabaseSO dataBase;
    GridData roadData;
    ObjectPlacer objectPlacer;
    Quaternion rotation;
    Vector3 offset;

    public PlacementState(int ID,
                          Grid grid,
                          PreviewSystem previewSystem,
                          ObjectDatabaseSO dataBase,
                          GridData roadData,
                          ObjectPlacer objectPlacer,
                          Quaternion rotation)
    {
        this.ID = ID;
        this.grid = grid;
        this.previewSystem = previewSystem;
        this.dataBase = dataBase;
        this.roadData = roadData;
        this.objectPlacer = objectPlacer;
        this.rotation = rotation;

        selectedObjectIndex = dataBase.objectDataList.FindIndex(x => x.ID == ID);
        if(selectedObjectIndex > -1)
        {
            previewSystem.StartShowingPlacementPreview(dataBase.objectDataList[selectedObjectIndex].Prefab,
                                                       dataBase.objectDataList[selectedObjectIndex].Size,
                                                       rotation);
        }
        else
        {
            throw new System.Exception($"Object with ID {ID} not found in database");
        }
    }

    public void EndState()
    {
        previewSystem.StopShowingPlacementPreview();
    }

    public GameObject OnAction(Vector3Int gridPosition, Quaternion rotation, Transform structureParent)
    {
        bool placementValidity = CheckPlacementValidity(gridPosition, selectedObjectIndex);
        if(!placementValidity)
        {
            return null;
        }

        int index = objectPlacer.PlacedObject(dataBase.objectDataList[selectedObjectIndex].Prefab,
                                              gridPosition,
                                              offset,
                                              rotation,
                                              structureParent);

        roadData.AddObjectAt(gridPosition,
                             dataBase.objectDataList[selectedObjectIndex].Size,
                             dataBase.objectDataList[selectedObjectIndex].ID,
                             index,
                             rotation);

        CalculateOffset(dataBase.objectDataList[selectedObjectIndex].Size);
        previewSystem.UpdatePreviewPosition(grid.CellToLocal(gridPosition), offset, false);
        previewSystem.UpdatePreviewRotation(rotation);

        return objectPlacer.TryGetObjectAt(index);
    }

    private bool CheckPlacementValidity(Vector3Int gridPosition, int selectedObjectIndex)
    {
        return roadData.CanPlaceObjectAt(gridPosition, dataBase.objectDataList[selectedObjectIndex].Size);
    }

    public void UpdateState(Vector3Int gridPositon, Quaternion rotation)
    {
        bool placementValidity = CheckPlacementValidity(gridPositon, selectedObjectIndex);

        CalculateOffset(dataBase.objectDataList[selectedObjectIndex].Size);
        previewSystem.UpdatePreviewPosition(grid.CellToLocal(gridPositon), offset, placementValidity);
        previewSystem.UpdatePreviewRotation(rotation);
    }

    private void CalculateOffset(Vector2Int objectSize)
    {
        offset = new Vector3(objectSize.x* 0.5f, 0, objectSize.y* 0.5f);
    }


    
}
