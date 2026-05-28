using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridInteractionService : MonoBehaviour
{
    [SerializeField] InputManager inputManager;
    [SerializeField] Grid grid;

    private Vector3 mousePosition;
    private Vector3Int gridPosition;

    public bool IsPointerOverUI()
    {
        return inputManager.isPointerOverUI;
    }

    public Vector3 GetMousePosition()
    {
        mousePosition = inputManager.GetSelectedPosition();
        return mousePosition;
    }

    public Vector3Int GetGridPosition()
    {
        gridPosition = grid.WorldToCell(GetMousePosition());
        return gridPosition;
    }
}
