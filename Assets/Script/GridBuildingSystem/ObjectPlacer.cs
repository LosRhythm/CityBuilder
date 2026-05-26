using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public delegate void ListGameObjectChanged(GameObject placedGameObject);

public class ObjectPlacer : MonoBehaviour
{
    [SerializeField] private List<GameObject> placedGameObject = new();
    [SerializeField] private Dictionary<Vector3, GameObject> placedGameObjectPosition = new();

    public int PlacedObject(GameObject prefab, Vector3Int gridPosition, Vector3 offset, Quaternion rotation, Transform structureParent)
    {
        GameObject objectToPlace = Instantiate(prefab, structureParent);
        objectToPlace.transform.position = gridPosition + offset;
        objectToPlace.transform.rotation = rotation;
        placedGameObjectPosition.Add(gridPosition + offset, objectToPlace);
        placedGameObject.Add(objectToPlace);

        return placedGameObject.Count - 1;
    }

    public void RemoveObjectAt(int gameObjectIndex)
    {
        if(placedGameObject.Count <= gameObjectIndex || placedGameObject[gameObjectIndex] == null)
            return;


        GameObject objectToRemove = placedGameObject[gameObjectIndex];
        Vector3 positionToRemove = objectToRemove.transform.position;
        Destroy(objectToRemove);

        placedGameObject.RemoveAt(gameObjectIndex);
        placedGameObjectPosition.Remove(positionToRemove);
        

    }

    public GameObject ReplaceObjectAt(int gameObjectIndex, GameObject newPrefab, Quaternion rotation, Transform structureParent)
    {
        if(placedGameObject.Count <= gameObjectIndex || placedGameObject[gameObjectIndex] == null)
            return null;
        
        GameObject objectToRemove = placedGameObject[gameObjectIndex];
        Vector3 objectToRemovePosition = objectToRemove.transform.position;
        Destroy(objectToRemove);
        
        placedGameObject[gameObjectIndex] = Instantiate(newPrefab, objectToRemovePosition, rotation, structureParent);
        placedGameObjectPosition[objectToRemovePosition] = placedGameObject[gameObjectIndex];
        return placedGameObject[gameObjectIndex];
    }

    public GameObject TryGetObjectAt(Vector3 gameObjectPosition)
    {
        if(!placedGameObjectPosition.ContainsKey(gameObjectPosition))
            return null;
        return placedGameObjectPosition[gameObjectPosition];
    }

    public GameObject TryGetObjectAt(int gameObjectIndex)
    {
        if(placedGameObject.Count <= gameObjectIndex || placedGameObject[gameObjectIndex] == null)
            return null;
        return placedGameObject[gameObjectIndex];
    }

    public int GetObjectCount()
    {
        return placedGameObject.Count;
    }

}
