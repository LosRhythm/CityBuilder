using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingAreaManager : MonoBehaviour
{
    [SerializeField] private BuildingAreaDatabase buildingAreaDatabase;
    [SerializeField] private PlacementSystem placementSystem;
    [SerializeField] private RoadManager roadManager;

    // Start is called before the first frame update
    void Start()
    {
        if (placementSystem == null)
        {
            placementSystem = FindObjectOfType<PlacementSystem>();
        }
        if (placementSystem == null)
        {
            Debug.LogError("PlacementSystem not found in the scene");
            return;
        }
        if (roadManager == null)
        {
            roadManager = FindObjectOfType<RoadManager>();
        }
        if (roadManager == null)
        {
            Debug.LogError("RoadManager not found in the scene");
            return;
        }

        EventBus.Instance.Listen<GameObject, bool>(GameEvent.OnContactBuildingAreaManager, ModifyEnableToBuildArea);
        //placementSystem.OnContactBuildingAreaManager += ModifyEnableToBuildArea;
        EventBus.Instance.Listen<GameObject, bool>(GameEvent.OnStructureChanged, ModifyEnableToBuildArea);
        //roadManager.OnStructureChanged += ModifyEnableToBuildArea;


    }

    //根据道路的位置，方向，判断道路的类型，添加到可建造区域中
    //一单位长度的道路，对应可建造区域的两个位置，大小为1*2
    private void ModifyEnableToBuildArea(GameObject placedGameObject, bool isRemoving)
    {
        Quaternion roadRotation = placedGameObject.transform.rotation;
        Vector3 roadPosition = placedGameObject.transform.position;
        Vector3 tempPosition = roadPosition;

        if (isRemoving == false)
        {
            //添加可建造区域
            if (placedGameObject.tag == roadManager.roadStraightPathTag)
            {
                if (roadRotation == Quaternion.identity || roadRotation == Quaternion.Euler(0, 180, 0) || roadRotation == Quaternion.Euler(0, -180, 0))
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition + Vector3.forward);
                    tempPosition = roadPosition;
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition - Vector3.forward);
                }
                else
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition + Vector3.right);
                    tempPosition = roadPosition;
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition - Vector3.right);
                }
            }
            else if (placedGameObject.tag == roadManager.roadBendSquareTag)
            {
                if (roadRotation == Quaternion.identity)
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition - Vector3.forward);
                    tempPosition = roadPosition;
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition - Vector3.right);
                }
                else if (roadRotation == Quaternion.Euler(0, 90, 0))
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition - Vector3.right);
                    tempPosition = roadPosition;
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition + Vector3.forward);
                }
                else if (roadRotation == Quaternion.Euler(0, 180, 0))
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition + Vector3.forward);
                    tempPosition = roadPosition;
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition + Vector3.right);
                }
                else
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition + Vector3.right);
                    tempPosition = roadPosition;
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition - Vector3.forward);
                }
            }
            else if (placedGameObject.tag == roadManager.roadIntersectionPathTag)
            {
                if (roadRotation == Quaternion.identity)
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition - Vector3.forward);
                }
                else if (roadRotation == Quaternion.Euler(0, 90, 0))
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition - Vector3.right);
                }
                else if (roadRotation == Quaternion.Euler(0, 180, 0))
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition + Vector3.forward);
                }
                else
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.AddEnableToBuildArea(tempPosition = tempPosition + Vector3.right);
                }
            }
        }
        else
        {
            //删除可建造区域
            if (placedGameObject.tag == roadManager.roadStraightPathTag)
            {
                if (roadRotation == Quaternion.identity || roadRotation == Quaternion.Euler(0, 180, 0) || roadRotation == Quaternion.Euler(0, -180, 0))
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition + Vector3.forward);
                    tempPosition = roadPosition;
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition - Vector3.forward);
                }
                else
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition + Vector3.right);
                    tempPosition = roadPosition;
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition - Vector3.right);
                }
            }
            else if (placedGameObject.tag == roadManager.roadBendSquareTag)
            {
                if (roadRotation == Quaternion.identity)
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition - Vector3.forward);
                    tempPosition = roadPosition;
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition - Vector3.right);
                }
                else if (roadRotation == Quaternion.Euler(0, 90, 0))
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition - Vector3.right);
                    tempPosition = roadPosition;
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition + Vector3.forward);
                }
                else if (roadRotation == Quaternion.Euler(0, 180, 0))
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition + Vector3.forward);
                    tempPosition = roadPosition;
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition + Vector3.right);
                }
                else
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition + Vector3.right);
                    tempPosition = roadPosition;
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition - Vector3.forward);
                }
            }
            else if (placedGameObject.tag == roadManager.roadIntersectionPathTag)
            {
                if (roadRotation == Quaternion.identity)
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition - Vector3.forward);
                }
                else if (roadRotation == Quaternion.Euler(0, 90, 0))
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition - Vector3.right);
                }
                else if (roadRotation == Quaternion.Euler(0, 180, 0))
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition + Vector3.forward);
                }
                else
                {
                    for (int i = 0; i < 2; i++)
                        buildingAreaDatabase.RemoveEnableToBuildArea(tempPosition = tempPosition + Vector3.right);
                }
            }
        }

    }

    private void OnDestroy()
    {
        EventBus.Instance.Unlisten<GameObject, bool>(GameEvent.OnStructureChanged, ModifyEnableToBuildArea);
        EventBus.Instance.Unlisten<GameObject, bool>(GameEvent.OnContactBuildingAreaManager, ModifyEnableToBuildArea);
    }



}
