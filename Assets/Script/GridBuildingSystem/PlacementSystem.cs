using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public delegate void OnPlaceStructure(GameObject placedGameObject);
public delegate void OnContactBuildingAreaManager(GameObject contactGameObject, bool isRemoving);
public class PlacementSystem : MonoBehaviour
{
    [Header("==== PLACEMENT SETTINGS ====")]
    [SerializeField] InputManager inputManager;
    [SerializeField] PlayerInput playerInput;
    [SerializeField] PreviewSystem previewSystem;
    [SerializeField] Grid grid;
    [SerializeField] ObjectDatabaseSO dataBase;
    [SerializeField] ObjectPlacer objectPlacer;
    [SerializeField] Transform structureParent;
    [SerializeField] GameObject gridVisualization;
    private int ID = -1;

    private IBuildingState buildingState;
    Quaternion rotation = Quaternion.identity;

    private GridData roadData;
    private Vector3Int lastDetectedPositio = Vector3Int.zero;
    public event OnPlaceStructure OnPlaceStructure;
    public event OnContactBuildingAreaManager OnContactBuildingAreaManager;

    void Start()
    {
        StopPlacement();
        rotation = Quaternion.identity;
        roadData = new GridData();
        if (roadData == null)
        {
            Debug.LogError($"RoadData is null {this}");
        }
    }

    public void StartPlacement(int ID)
    {
        this.ID = ID;
        StopPlacement();
        rotation = Quaternion.identity;
        gridVisualization.SetActive(true);

        buildingState = new PlacementState(this.ID, 
                                           grid,
                                           previewSystem,
                                           dataBase,
                                           roadData,
                                           objectPlacer,
                                           rotation);

        playerInput.onConfirm += PlaceStructure;
        playerInput.onCancel += StopPlacement;

        playerInput.onTurn += Turn;
    }

    public void StartRemoving()
    {
        StopPlacement();
        gridVisualization.SetActive(false);
        buildingState = new RemovingState(grid,
                                          previewSystem,
                                          roadData,
                                          objectPlacer);
        playerInput.onConfirm += PlaceStructure;
        playerInput.onCancel += StopPlacement;

        playerInput.onTurn += Turn;
    }

    private void PlaceStructure()
    {
        if (inputManager.isPointerOverUI)
        {
            return;
        }

        Vector3 mousePosition = inputManager.GetSelectedPosition();
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);
        GameObject placedObject = buildingState.OnAction(gridPosition, rotation, structureParent);

        if (this.ID == 0)
        {
            if (buildingState is PlacementState && placedObject != null)
            {
                ModifyContactBuildingAreaManager(placedObject, false);
                OnPlaceStructureTrigger(placedObject);
            }
            else if (buildingState is RemovingState && placedObject != null)
            {
                ModifyContactBuildingAreaManager(placedObject, true);
                Vector3[] directions = { Vector3.forward, Vector3.back, Vector3.left, Vector3.right };
                GameObject neighborObject = null;
                foreach (var dir in directions)
                {
                    Vector3 neighborGridPosition = gridPosition + dir + CalculateOffset(new Vector2Int(1, 1));
                    // 检查是否有其他结构在相邻位置
                    neighborObject = objectPlacer.TryGetObjectAt(neighborGridPosition);
                    if (neighborObject != null)
                    {
                        OnPlaceStructureTrigger(neighborObject);
                    }
                }
            }
        }

    }

    private void StopPlacement()
    {
        if (buildingState == null)
            return;
        gridVisualization.SetActive(false);
        buildingState.EndState();
        playerInput.onConfirm -= PlaceStructure;
        playerInput.onCancel -= StopPlacement;
        lastDetectedPositio = Vector3Int.zero;
        buildingState = null;

        playerInput.onTurn -= Turn;
    }

    void Update()
    {
        if (buildingState == null)
            return;
        Vector3 mousePosition = inputManager.GetSelectedPosition();
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);

        if (lastDetectedPositio != gridPosition)
        {
            buildingState.UpdateState(gridPosition, rotation);
            lastDetectedPositio = gridPosition;
        }
    }

    private void Turn()
    {
        SetRotation(Quaternion.Euler(0, 90, 0));
        previewSystem.UpdatePreviewRotation(rotation);
    }

    private Quaternion SetRotation(Quaternion targetRotation)
    {
        rotation *= targetRotation;
        return rotation;
    }

    private void OnPlaceStructureTrigger(GameObject placedGameObject)
    {
        OnPlaceStructure?.Invoke(placedGameObject);
    }

    private void ModifyContactBuildingAreaManager(GameObject contactGameObject, bool isRemoving)
    {
        OnContactBuildingAreaManager?.Invoke(contactGameObject, isRemoving);
    }

    private Vector3 CalculateOffset(Vector2Int objectSize)
    {
        return new Vector3(objectSize.x * 0.5f, 0, objectSize.y * 0.5f);
    }

    public GridData GetRoadData()
    {
        return roadData;
    }

    public ObjectPlacer GetObjectPlacer()
    {
        return objectPlacer;
    }




}
