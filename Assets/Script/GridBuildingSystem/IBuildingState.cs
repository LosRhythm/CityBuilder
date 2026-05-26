using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IBuildingState 
{
    void EndState();
    GameObject OnAction(Vector3Int gridPosition, Quaternion rotation,Transform structureTransform);
    void UpdateState(Vector3Int gridPosition, Quaternion rotation);
}
