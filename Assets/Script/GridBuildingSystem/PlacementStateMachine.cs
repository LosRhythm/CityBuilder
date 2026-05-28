using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 管理状态切换
/// </summary>
public class PlacementStateMachine : MonoBehaviour
{
    public IBuildingState currentState { get; private set; }
    public Quaternion currentRotation { get; private set; }


    public void EnterPlaceState(int ID, ObjectDatabaseSO dataBase, PlacementContext ctx, Quaternion rotation)
    {
        currentState = new PlacementState(dataBase.objectDataList[ID], ctx, rotation);
        currentRotation = rotation;
    }

    public void EnterRemoveState(Grid grid, PreviewSystem previewSystem, GridData roadData, ObjectPlacer objectPlacer)
    {
        currentState = new RemovingState(grid, previewSystem, roadData, objectPlacer);
        currentRotation = Quaternion.identity;
    }

    public void EnterIdleState()
    {
        currentState = null;
        currentRotation = Quaternion.identity;
    }

    public void Rotate(Quaternion delta)
    {
        currentRotation *= delta;
    }

}
