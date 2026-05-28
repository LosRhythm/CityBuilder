using UnityEngine;

/// <summary>
/// 执行放置，移除操作
/// </summary>
public class PlacementExecutor : MonoBehaviour
{
    [SerializeField] PlacementStateMachine placementStateMachine;
    [SerializeField] GridInteractionService gridInteractionService;
    [SerializeField] PreviewSystem previewSystem;

    PlacementContext ctx;       // 由PlacementSystem在Start时注入
    Transform structureParent;   // 由PlacementSystem在Start时注入

    public void Initialize(PlacementContext ctx, Transform structureParent)
    {
        this.ctx = ctx;
        this.structureParent = structureParent;
    }

    void Start()
    {
        EventBus.Instance.Listen(GameEvent.OnConfirm, ExecutePlace);
        EventBus.Instance.Listen(GameEvent.OnCancel, CancelPlacement);
        EventBus.Instance.Listen(GameEvent.OnTurn, ExecuteTurn);
    }

    void OnDestroy()
    {
        EventBus.Instance.Unlisten(GameEvent.OnConfirm, ExecutePlace);
        EventBus.Instance.Unlisten(GameEvent.OnCancel, CancelPlacement);
        EventBus.Instance.Unlisten(GameEvent.OnTurn, ExecuteTurn);
    }

    // 放置/移除执行
    void ExecutePlace()
    {
        if (placementStateMachine.currentState == null)
            return;
        if (gridInteractionService.IsPointerOverUI())
            return;

        Vector3Int gridPosition = gridInteractionService.GetGridPosition();

        GameObject placedObject = placementStateMachine.currentState.OnAction(gridPosition, placementStateMachine.currentRotation, structureParent);

        if (placedObject == null)
            return;

        // 后置处理： 判断是道路还是建筑，触发对应事件
        HandlePostPlacement(placedObject, gridPosition);


    }

    void HandlePostPlacement(GameObject placedObject, Vector3Int gridPosition)
    {
        if (placedObject.CompareTag("StraightPath")
    || placedObject.CompareTag("IntersectionPath")
    || placedObject.CompareTag("CrossroadPath")
    || placedObject.CompareTag("BendSquare"))
        {
            if (placementStateMachine.currentState is PlacementState)
            {
                EventBus.Instance.Trigger(GameEvent.OnContactBuildingAreaManager, placedObject, false);
                EventBus.Instance.Trigger(GameEvent.OnPlaceStructure, placedObject);
                //ModifyContactBuildingAreaManager(placedObject, false);
            }
            else if (placementStateMachine.currentState is RemovingState)
            {
                EventBus.Instance.Trigger(GameEvent.OnContactBuildingAreaManager, placedObject, true);
                //ModifyContactBuildingAreaManager(placedObject, true);

                // 采用事件总线触发可建造区域变更事件
                EventBus.Instance.Trigger(GameEvent.OnEnableToBuildAreaChanged, placedObject);
                //OnEnableToBuildAreaChangedTrigger(placedObject);


                Vector3[] directions = { Vector3.forward, Vector3.back, Vector3.left, Vector3.right };
                foreach (var dir in directions)
                {
                    Vector3 neighborGridPosition = gridPosition + dir + OffsetCalculator.GetLeftButtomToCenterOffset(Vector2Int.one);
                    // 检查是否有其他结构在相邻位置
                    GameObject neighborObject = ctx.objectPlacer.TryGetObjectAt(neighborGridPosition);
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


    void CancelPlacement()
    {
        placementStateMachine.currentState?.EndState();
        placementStateMachine.EnterIdleState();
    }

    void ExecuteTurn()
    {
        placementStateMachine.Rotate(Quaternion.Euler(0, 90, 0));
        previewSystem.UpdatePreviewRotation(placementStateMachine.currentRotation);
    }
}
