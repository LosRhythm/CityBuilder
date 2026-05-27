using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public delegate void OnPlaceStructure(GameObject placedGameObject);
public delegate void OnContactBuildingAreaManager(GameObject contactGameObject, bool isRemoving);
public delegate void OnEnableToBuildAreaChanged(GameObject roadGameObject);
public class PlacementSystem : MonoBehaviour
{
    [Header("==== PLACEMENT SETTINGS ====")]
    [SerializeField] InputManager inputManager;
    [SerializeField] PlayerInput playerInput;
    [SerializeField] PreviewSystem previewSystem;
    [SerializeField] Grid grid;
    [SerializeField] ObjectDatabaseSO dataBase;
    [SerializeField] BuildingAreaDatabase buildingAreaDatabase;
    [SerializeField] BuildingAreaManager buildingAreaManager;
    [SerializeField] ObjectPlacer objectPlacer;
    [SerializeField] Transform structureParent;
    [SerializeField] GameObject gridVisualization;
    private int ID = -1;

    private IBuildingState buildingState;
    Quaternion rotation = Quaternion.identity;

    private GridData roadData;
    private Vector3Int lastDetectedPositio = Vector3Int.zero;
    private PlacementContext ctx;


    void Start()
    {
        StopPlacement();
        rotation = Quaternion.identity;
        roadData = new GridData();
        if (roadData == null)
        {
            Debug.LogError($"RoadData is null {this}");
        }

        ctx = new PlacementContext();

        ctx.roadData = roadData;
        ctx.BuildingAreaDatabase = buildingAreaDatabase;
        ctx.objectPlacer = objectPlacer;
        ctx.previewSystem = previewSystem;
        ctx.grid = grid;
        ctx.structureParent = structureParent;

    }

    public void StartPlacement(int ID)
    {
        this.ID = ID;
        StopPlacement();
        rotation = Quaternion.identity;
        gridVisualization.SetActive(true);

        buildingState = new PlacementState(dataBase.objectDataList[ID],
                                           ctx,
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

        if(placedObject == null)
            return;
        if (placedObject.CompareTag("StraightPath")
            || placedObject.CompareTag("IntersectionPath")
            || placedObject.CompareTag("CrossroadPath")
            || placedObject.CompareTag("BendSquare"))
        {
            if (buildingState is PlacementState)
            {
                EventBus.Instance.Trigger(GameEvent.OnContactBuildingAreaManager, placedObject, false);
                EventBus.Instance.Trigger(GameEvent.OnPlaceStructure, placedObject);
                //ModifyContactBuildingAreaManager(placedObject, false);
            }
            else if (buildingState is RemovingState)
            {
                EventBus.Instance.Trigger(GameEvent.OnContactBuildingAreaManager, placedObject, true);
                //ModifyContactBuildingAreaManager(placedObject, true);

                // 采用事件总线触发可建造区域变更事件
                EventBus.Instance.Trigger(GameEvent.OnEnableToBuildAreaChanged, placedObject);
                //OnEnableToBuildAreaChangedTrigger(placedObject);


                Vector3[] directions = { Vector3.forward, Vector3.back, Vector3.left, Vector3.right };
                GameObject neighborObject = null;
                foreach (var dir in directions)
                {
                    Vector3 neighborGridPosition = gridPosition + dir + CalculateOffset(new Vector2Int(1, 1));
                    // 检查是否有其他结构在相邻位置
                    neighborObject = objectPlacer.TryGetObjectAt(neighborGridPosition);
                    if (neighborObject != null)
                    {
                        // 采用事件总线触发结构放置事件
                        EventBus.Instance.Trigger(GameEvent.OnPlaceStructure, neighborObject);
                        //OnPlaceStructureTrigger(neighborObject);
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

#region 物体转向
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
#endregion

#region 杂项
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


    #endregion

}
