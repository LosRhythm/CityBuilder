using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class BuildingAreaDatabase : MonoBehaviour
{
    [SerializeField] public List<Vector3> enableToBuildArea = new();
    [SerializeField] public List<Vector3> enableToBuildAreaWithoutRepeat = new();

    public void AddEnableToBuildArea(Vector3 position)
    {
        enableToBuildArea.Add(position);
        if (!enableToBuildAreaWithoutRepeat.Contains(position))
        {
            enableToBuildAreaWithoutRepeat.Add(position);
        }
    }

    public bool IsEnableToBuildAt(Vector3 position) => enableToBuildArea.Contains(position);

    public bool IsEnableToBuildAtWithoutRepeat(Vector3 position) => enableToBuildAreaWithoutRepeat.Contains(position);

    public void RemoveEnableToBuildArea(Vector3 position)
    {
        if (enableToBuildAreaWithoutRepeat.Contains(position) && !IsElementDuplicated(position))
        {
            enableToBuildAreaWithoutRepeat.Remove(position);
        }
        if (!enableToBuildArea.Contains(position))
        {
            return;
        }
        enableToBuildArea.Remove(position);
        
    }

    private bool IsElementDuplicated(Vector3 position) => enableToBuildArea.FindAll(x => x.Equals(position)).Count >= 2;


#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        foreach (var position in enableToBuildArea)
        {
            Gizmos.DrawWireSphere(position, 0.1f);
        }

        Gizmos.color = Color.green;
        foreach (var position in enableToBuildAreaWithoutRepeat)
        {
            Gizmos.DrawWireSphere(position, 0.15f);
        }
    }

#endif



}
