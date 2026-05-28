using UnityEngine;

public class PlacementSystem : MonoBehaviour
{
    [Header("==== SERVICES ====")]
    [SerializeField] InputManager inputManager;
    [SerializeField] PreviewSystem previewSystem;
    [SerializeField] Grid grid;
    [SerializeField] ObjectDatabaseSO dataBase;
    [SerializeField] Transform structureParent;
    [SerializeField] GameObject gridVisualization;

    [Header("==== SUB-COMPONENTS ====")]
    [SerializeField] PlacementExecutor executor;
    [SerializeField] PlacementStateMachine stateMachine;
    [SerializeField] GridInteractionService gridInteractionService;
    [SerializeField] PlacementInputHandler inputHandler;

    private PlacementContext ctx;
    private GridData roadData;
    private Vector3Int lastDetectedPositio = Vector3Int.zero;


    void Start()
    {
        roadData = new GridData();
        ctx = new PlacementContext
        {
            roadData = roadData,
            BuildingAreaDatabase = FindObjectOfType<BuildingAreaDatabase>(),
            objectPlacer = FindObjectOfType<ObjectPlacer>(),
            previewSystem = previewSystem,
            grid = grid,
            structureParent = structureParent,
        };
        executor.Initialize(ctx, structureParent);
    }

    public void StartPlacement(int ID)
    {
        StopPlacement();
        gridVisualization.SetActive(true);
        stateMachine.EnterPlaceState(ID, dataBase, ctx, Quaternion.identity);
        inputHandler.ListenInput();
    }

    public void StartRemoving()
    {
        StopPlacement();
        gridVisualization.SetActive(false);
        stateMachine.EnterRemoveState(grid,
                                      previewSystem,
                                      roadData,
                                      ctx.objectPlacer);
        inputHandler.ListenInput();
    }

    private void StopPlacement()
    {
        stateMachine.currentState?.EndState();
        stateMachine.EnterIdleState();
        inputHandler.UnlistenInput();
        gridVisualization.SetActive(false);
        lastDetectedPositio = Vector3Int.zero;
    }

    void Update()
    {
        if (stateMachine.currentState == null)
            return;
        
        Vector3Int gridPosition = gridInteractionService.GetGridPosition();

        if (lastDetectedPositio != gridPosition)
        {
            stateMachine.currentState.UpdateState(gridPosition, stateMachine.currentRotation);
            lastDetectedPositio = gridPosition;
        }
    }

    public GridData GetRoadData()
    {
        return roadData;
    }

    public ObjectPlacer GetObjectPlacer()
    {
        return ctx.objectPlacer;
    }


}
