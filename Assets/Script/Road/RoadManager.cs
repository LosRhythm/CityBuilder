using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum RoadDirection
{
    Vertical,
    Horizontal,
    All,
    None
}


public class RoadManager : MonoBehaviour
{
    [SerializeField] private Grid grid;
    [SerializeField] private Transform structureParent;
    [SerializeField] private PlacementSystem placementSystem;
    private ObjectPlacer objectPlacer;
    private GridData roadData;
    private GameObject currentRoad;
    private RoadType roadType;


    [SerializeField] GameObject roadBendSquare;
    [SerializeField] public string roadBendSquareTag = "BendSquare";
    [SerializeField] GameObject roadCrossroadPath;
    [SerializeField] public string roadCrossroadPathTag = "CrossroadPath";
    [SerializeField] GameObject roadIntersectionPath;
    [SerializeField] public string roadIntersectionPathTag = "IntersectionPath";
    [SerializeField] GameObject roadStraightPath;
    [SerializeField] public string roadStraightPathTag = "StraightPath";


    //获取当前道路的位置，方向
    //获取当前道路四周的道路
    //判断四周道路四周的道路是否还有其他道路
    //根据判断结果判断四周道路的类型类型
    void Start()
    {
        placementSystem = FindObjectOfType<PlacementSystem>();
        if (placementSystem == null)
        {
            Debug.LogError($"PlacementSystem is null {this}");
            return;
        }
        objectPlacer = placementSystem.GetObjectPlacer();
        if (objectPlacer == null)
        {
            Debug.LogError($"ObjectPlacer is null {this}");
            return;
        }

        EventBus.Instance.Listen<GameObject>(GameEvent.OnPlaceStructure, GetCurrentRoad);
        //placementSystem.OnPlaceStructure += GetCurrentRoad;

        roadData = placementSystem.GetRoadData();
        if (roadData == null)
        {
            Debug.LogError($"RoadData is null {this}");
        }
    }

    private void GetCurrentRoad(GameObject placedGameObject)
    {
        if (placedGameObject == null)
            return;
        currentRoad = placedGameObject;


        UpdateCurrentRoadType(currentRoad);
        UpdateSurroundingRoadType(currentRoad);

    }

    #region 更新当前和四周道路的类型和方向
    void UpdateCurrentRoadType(GameObject currentRoad)
    {
        if (currentRoad == null)
            return;

        int currentRoadCount = JudgeSurroundingRoad(currentRoad);
        GameObject currentRoadType = JudgeRoadType(currentRoad, currentRoadCount);
        Quaternion currentRoadRotate = JudgeRoadRotation(currentRoad, currentRoadCount);
        if (currentRoadType != null)
        {
            ModifyRoadType(currentRoad, currentRoadType, currentRoadRotate);
        }

        UpdateRoadInfo(currentRoad, currentRoadCount, GetRoadDirection(currentRoad));
    }

    void UpdateSurroundingRoadType(GameObject currentRoad)
    {
        if (isRoadForward(currentRoad.transform.position))
        {
            GameObject forwardRoad = GetRoadForward(currentRoad);
            int currentForwardRoadCount = JudgeSurroundingRoad(forwardRoad);
            GameObject forwardRoadType = JudgeRoadType(forwardRoad, currentForwardRoadCount);
            Quaternion forwardRoadRotate = JudgeRoadRotation(forwardRoad, currentForwardRoadCount);

            if (forwardRoadType != null)
            {
                ModifyRoadType(forwardRoad, forwardRoadType, forwardRoadRotate);
            }

            UpdateRoadInfo(forwardRoad, currentForwardRoadCount, GetRoadDirection(forwardRoad));
        }

        if (isRoadBackward(currentRoad.transform.position))
        {
            GameObject backwardRoad = GetRoadBackward(currentRoad);
            int currentBackwardRoadCount = JudgeSurroundingRoad(backwardRoad);
            GameObject backwardRoadType = JudgeRoadType(backwardRoad, currentBackwardRoadCount);
            Quaternion backwardRoadRotate = JudgeRoadRotation(backwardRoad, currentBackwardRoadCount);

            if (backwardRoadType != null)
            {
                ModifyRoadType(backwardRoad, backwardRoadType, backwardRoadRotate);
            }

            UpdateRoadInfo(backwardRoad, currentBackwardRoadCount, GetRoadDirection(backwardRoad));
        }

        if (isRoadLeft(currentRoad.transform.position))
        {
            GameObject leftRoad = GetRoadLeft(currentRoad);
            int currentLeftRoadCount = JudgeSurroundingRoad(leftRoad);
            GameObject leftRoadType = JudgeRoadType(leftRoad, currentLeftRoadCount);
            Quaternion leftRoadRotate = JudgeRoadRotation(leftRoad, currentLeftRoadCount);

            if (leftRoadType != null)
            {
                ModifyRoadType(leftRoad, leftRoadType, leftRoadRotate);
            }

            UpdateRoadInfo(leftRoad, currentLeftRoadCount, GetRoadDirection(leftRoad));
        }

        if (isRoadRight(currentRoad.transform.position))
        {
            GameObject rightRoad = GetRoadRight(currentRoad);
            int currentRightRoadCount = JudgeSurroundingRoad(rightRoad);
            GameObject rightRoadType = JudgeRoadType(rightRoad, currentRightRoadCount);
            Quaternion rightRoadRotate = JudgeRoadRotation(rightRoad, currentRightRoadCount);

            if (rightRoadType != null)
            {
                ModifyRoadType(rightRoad, rightRoadType, rightRoadRotate);
            }

            UpdateRoadInfo(rightRoad, currentRightRoadCount, GetRoadDirection(rightRoad));
        }
    }
    #endregion

    #region 判断四周道路是否存在
    //判断前方是否有道路连接
    bool isRoadForward(Vector3 currentPosition)
    {
        currentPosition += Vector3.forward;
        return objectPlacer.TryGetObjectAt(currentPosition);
    }

    // 获取前方道路
    GameObject GetRoadForward(GameObject currentRoad)
    {
        if (isRoadForward(currentRoad.transform.position))
            return objectPlacer.TryGetObjectAt(currentRoad.transform.position + Vector3.forward);
        return null;
    }

    bool isRoadBackward(Vector3 currentPosition)
    {
        currentPosition -= Vector3.forward;
        return objectPlacer.TryGetObjectAt(currentPosition);
    }

    GameObject GetRoadBackward(GameObject currentRoad)
    {
        if (isRoadBackward(currentRoad.transform.position))
            return objectPlacer.TryGetObjectAt(currentRoad.transform.position + Vector3.back);
        return null;
    }

    bool isRoadLeft(Vector3 currentPosition)
    {
        currentPosition += Vector3.left;
        return objectPlacer.TryGetObjectAt(currentPosition);
    }

    GameObject GetRoadLeft(GameObject currentRoad)
    {
        if (isRoadLeft(currentRoad.transform.position))
            return objectPlacer.TryGetObjectAt(currentRoad.transform.position + Vector3.left);
        return null;
    }

    bool isRoadRight(Vector3 currentPosition)
    {
        currentPosition += Vector3.right;
        return objectPlacer.TryGetObjectAt(currentPosition);
    }

    GameObject GetRoadRight(GameObject currentRoad)
    {
        if (isRoadRight(currentRoad.transform.position))
            return objectPlacer.TryGetObjectAt(currentRoad.transform.position + Vector3.right);
        return null;
    }

    #endregion

    #region 判断道路方向
    //判断当前道路的方向
    RoadDirection GetRoadDirection(GameObject currentRoad)
    {
        if (currentRoad.transform.rotation == Quaternion.Euler(0, 0, 0)
            || currentRoad.transform.rotation == Quaternion.Euler(0, 180, 0)
            || currentRoad.transform.rotation == Quaternion.Euler(0, -180, 0)
            || currentRoad.transform.rotation == Quaternion.Euler(0, -360, 0))
            return RoadDirection.Horizontal;
        else
            return RoadDirection.Vertical;
    }


    #endregion

    #region 判断当前道路的连通量
    int JudgeSurroundingRoad(GameObject currentRoad)
    {
        RoadDirection currentRoadDirection = GetRoadDirection(currentRoad);
        bool hasNorthRoad = isRoadForward(currentRoad.transform.position);
        bool hasSouthRoad = isRoadBackward(currentRoad.transform.position);
        bool hasEastRoad = isRoadRight(currentRoad.transform.position);
        bool hasWestRoad = isRoadLeft(currentRoad.transform.position);

        int currentSurroundingRoadCount = 0;
        int currentNorthRoadCount = 0;
        int currentSouthRoadCount = 0;
        int currentEastRoadCount = 0;
        int currentWestRoadCount = 0;

        RoadDirection northRoadDirection = RoadDirection.None;
        RoadDirection southRoadDirection = RoadDirection.None;
        RoadDirection eastRoadDirection = RoadDirection.None;
        RoadDirection westRoadDirection = RoadDirection.None;



        if (hasNorthRoad)
        {
            currentNorthRoadCount = GetRoadConnectedCount(GetRoadForward(currentRoad));
            northRoadDirection = GetRoadDirection(GetRoadForward(currentRoad));
            currentSurroundingRoadCount++;
        }
        if (hasSouthRoad)
        {
            currentSouthRoadCount = GetRoadConnectedCount(GetRoadBackward(currentRoad));
            southRoadDirection = GetRoadDirection(GetRoadBackward(currentRoad));
            currentSurroundingRoadCount++;
        }
        if (hasEastRoad)
        {
            currentEastRoadCount = GetRoadConnectedCount(GetRoadRight(currentRoad));
            eastRoadDirection = GetRoadDirection(GetRoadRight(currentRoad));
            currentSurroundingRoadCount++;
        }
        if (hasWestRoad)
        {
            currentWestRoadCount = GetRoadConnectedCount(GetRoadLeft(currentRoad));
            westRoadDirection = GetRoadDirection(GetRoadLeft(currentRoad));
            currentSurroundingRoadCount++;
        }

        // 连通量为0的情况
        if (currentSurroundingRoadCount == 0)
        {
            return 0;
        }

        // 连通量为1的情况
        if (currentSurroundingRoadCount == 1)
        {
            if (hasNorthRoad)
                if (currentRoadDirection == RoadDirection.Horizontal && northRoadDirection == RoadDirection.Horizontal)
                    return 0;
            if (hasSouthRoad)
                if (currentRoadDirection == RoadDirection.Horizontal && southRoadDirection == RoadDirection.Horizontal)
                    return 0;
            if (hasEastRoad)
                if (currentRoadDirection == RoadDirection.Vertical && eastRoadDirection == RoadDirection.Vertical)
                    return 0;
            if (hasWestRoad)
                if (currentRoadDirection == RoadDirection.Vertical && westRoadDirection == RoadDirection.Vertical)
                    return 0;
            return 1;
        }

        // 连通量为2的情况
        if (currentSurroundingRoadCount == 2)
        {
            if (hasNorthRoad && hasSouthRoad)
                if (currentRoadDirection == RoadDirection.Horizontal
                    && northRoadDirection == RoadDirection.Horizontal
                    && southRoadDirection == RoadDirection.Horizontal)
                    return 0;
            if (hasEastRoad && hasWestRoad)
                if (currentRoadDirection == RoadDirection.Vertical
                    && eastRoadDirection == RoadDirection.Vertical
                    && westRoadDirection == RoadDirection.Vertical)
                    return 0;
            if (hasNorthRoad && !hasSouthRoad)
                if (currentRoadDirection == RoadDirection.Horizontal
                    && northRoadDirection == RoadDirection.Horizontal)
                    return 1;
            if (!hasNorthRoad && hasSouthRoad)
                if (currentRoadDirection == RoadDirection.Horizontal
                    && southRoadDirection == RoadDirection.Horizontal)
                    return 1;
            if (hasEastRoad && !hasWestRoad)
                if (currentRoadDirection == RoadDirection.Vertical
                    && eastRoadDirection == RoadDirection.Vertical)
                    return 1;
            if (!hasEastRoad && hasWestRoad)
                if (currentRoadDirection == RoadDirection.Vertical
                    && westRoadDirection == RoadDirection.Vertical)
                    return 1;
            return 2;
        }

        // 连通量为3的情况
        if (currentSurroundingRoadCount == 3)
        {
            if (hasNorthRoad && hasSouthRoad)
                if (currentRoadDirection == RoadDirection.Horizontal
                    && northRoadDirection == RoadDirection.Horizontal
                    && southRoadDirection == RoadDirection.Horizontal)
                    return 1;
            if (hasEastRoad && hasWestRoad)
                if (currentRoadDirection == RoadDirection.Vertical
                    && eastRoadDirection == RoadDirection.Vertical
                    && westRoadDirection == RoadDirection.Vertical)
                    return 1;
            if (hasNorthRoad && !hasSouthRoad)
                if (currentRoadDirection == RoadDirection.Horizontal
                    && northRoadDirection == RoadDirection.Horizontal)
                    return 2;
            if (!hasNorthRoad && hasSouthRoad)
                if (currentRoadDirection == RoadDirection.Horizontal
                    && southRoadDirection == RoadDirection.Horizontal)
                    return 2;
            if (hasEastRoad && !hasWestRoad)
                if (currentRoadDirection == RoadDirection.Vertical
                    && eastRoadDirection == RoadDirection.Vertical)
                    return 2;
            if (!hasEastRoad && hasWestRoad)
                if (currentRoadDirection == RoadDirection.Vertical
                    && westRoadDirection == RoadDirection.Vertical)
                    return 2;
            return 3;
        }

        if (currentSurroundingRoadCount == 4)
        {
            if (currentRoadDirection == RoadDirection.Horizontal
                && northRoadDirection == RoadDirection.Horizontal
                && southRoadDirection == RoadDirection.Horizontal)
                return 2;
            if (currentRoadDirection == RoadDirection.Vertical
                && eastRoadDirection == RoadDirection.Vertical
                && westRoadDirection == RoadDirection.Vertical)
                return 2;
            return 4;
        }

        return 0;
    }
    #endregion

    #region 判断四周道路的类型
    GameObject JudgeRoadType(GameObject currentRoad, int currentSurroundingRoadCount)
    {
        Vector3 pos = currentRoad.transform.position;
        bool hasNorth = objectPlacer.TryGetObjectAt(pos + Vector3.forward);
        bool hasSouth = objectPlacer.TryGetObjectAt(pos - Vector3.forward);
        bool hasEast = objectPlacer.TryGetObjectAt(pos + Vector3.right);
        bool hasWest = objectPlacer.TryGetObjectAt(pos - Vector3.right);

        if (currentSurroundingRoadCount == 4)
        {
            roadType = RoadType.CrossroadPath;
            return roadCrossroadPath;
        }
        else if (currentSurroundingRoadCount == 3)
        {
            roadType = RoadType.IntersectionPath;
            return roadIntersectionPath;
        }
        else if (currentSurroundingRoadCount == 2)
        {
            if (!(hasNorth && hasSouth) && !(hasEast && hasWest))
            {
                roadType = RoadType.BendSquare;
                return roadBendSquare;
            }
            else
            {
                roadType = RoadType.StraightPath;
                return roadStraightPath;
            }
        }
        else if (currentSurroundingRoadCount == 1)
        {
            roadType = RoadType.StraightPath;
            return null;
        }

        roadType = RoadType.StraightPath;
        return null;
    }

    Quaternion JudgeRoadRotation(GameObject currentRoad, int currentSurroundingRoadCount)
    {
        int surroundingRoadCount = 0;
        Vector3 pos = currentRoad.transform.position;
        bool hasNorth = objectPlacer.TryGetObjectAt(pos + Vector3.forward);
        bool hasSouth = objectPlacer.TryGetObjectAt(pos - Vector3.forward);
        bool hasEast = objectPlacer.TryGetObjectAt(pos + Vector3.right);
        bool hasWest = objectPlacer.TryGetObjectAt(pos - Vector3.right);

        RoadDirection currentRoadDirection = GetRoadDirection(currentRoad);
        RoadDirection northRoadDirection = RoadDirection.None;
        RoadDirection southRoadDirection = RoadDirection.None;
        RoadDirection eastRoadDirection = RoadDirection.None;
        RoadDirection westRoadDirection = RoadDirection.None;

        if (hasNorth)
        {
            northRoadDirection = GetRoadDirection(GetRoadForward(currentRoad));
            surroundingRoadCount++;
        }
        if (hasSouth)
        {
            southRoadDirection = GetRoadDirection(GetRoadBackward(currentRoad));
            surroundingRoadCount++;
        }
        if (hasEast)
        {
            eastRoadDirection = GetRoadDirection(GetRoadRight(currentRoad));
            surroundingRoadCount++;
        }
        if (hasWest)
        {
            westRoadDirection = GetRoadDirection(GetRoadLeft(currentRoad));
            surroundingRoadCount++;
        }


        if (currentSurroundingRoadCount == 4)
            return Quaternion.identity;
        else if (currentSurroundingRoadCount == 3)
        {
            if (hasNorth && hasEast && hasWest)
                return Quaternion.identity;
            else if (hasNorth && hasEast && hasSouth)
                return Quaternion.Euler(0, 90, 0);
            else if (hasEast && hasSouth && hasWest)
                return Quaternion.Euler(0, 180, 0);
            else
                return Quaternion.Euler(0, 270, 0);
        }
        else if (currentSurroundingRoadCount == 2)
        {
            if (surroundingRoadCount == 2)
            {
                if (hasNorth && hasEast && !hasSouth && !hasWest)
                    return Quaternion.identity;
                else if (hasEast && hasSouth && !hasWest && !hasNorth)
                    return Quaternion.Euler(0, 90, 0);
                else if (hasSouth && hasWest && !hasNorth && !hasEast)
                    return Quaternion.Euler(0, 180, 0);
                else if (hasWest && hasNorth && !hasEast && !hasSouth)
                    return Quaternion.Euler(0, 270, 0);
                else if (hasNorth && hasSouth && !hasEast && !hasWest)
                {
                    if (northRoadDirection == RoadDirection.Vertical
                        || southRoadDirection == RoadDirection.Vertical)
                        return Quaternion.Euler(0, 90, 0);
                }
                else if (hasEast && hasWest && !hasNorth && !hasSouth)
                {
                    if (eastRoadDirection == RoadDirection.Horizontal
                        && westRoadDirection == RoadDirection.Horizontal)
                        return Quaternion.identity;
                }
            }
            else if (surroundingRoadCount == 3)
            {
                Debug.Log($"surroundingRoadCount: {surroundingRoadCount}");
                Debug.Log($"currentRoadDirection: {currentRoadDirection}");
                if (currentRoadDirection == RoadDirection.Horizontal)
                {
                    if ((hasNorth && northRoadDirection == RoadDirection.Horizontal) || (hasSouth && southRoadDirection == RoadDirection.Horizontal))
                    {
                        return Quaternion.identity;
                    }
                }

                else if (currentRoadDirection == RoadDirection.Vertical)
                {
                    if ((hasEast && eastRoadDirection == RoadDirection.Vertical) || (hasWest && westRoadDirection == RoadDirection.Vertical))
                    {
                        return Quaternion.Euler(0, 90, 0);
                    }
                }

            }
            else if (surroundingRoadCount == 4)
            {
                if (currentRoadDirection == RoadDirection.Horizontal)
                {
                    if ((hasNorth && northRoadDirection == RoadDirection.Horizontal) || (hasSouth && southRoadDirection == RoadDirection.Horizontal))
                    {
                        return Quaternion.identity;
                    }
                }
                else if (currentRoadDirection == RoadDirection.Vertical)
                {
                    if ((hasEast && eastRoadDirection == RoadDirection.Vertical) || (hasWest && westRoadDirection == RoadDirection.Vertical))
                    {
                        return Quaternion.Euler(0, 90, 0);
                    }
                }
                    
            }

        }
        else if (currentSurroundingRoadCount == 1)
            return Quaternion.identity;

        return Quaternion.identity;
    }

    #endregion

    #region 修改当前道路的类型
    void ModifyRoadType(GameObject currentRoad, GameObject newRoadType, Quaternion rotation)
    {
        EventBus.Instance.Trigger(GameEvent.OnStructureChanged, currentRoad, true);
        //OnStructureChangedTrigger(currentRoad, true);   //删除当前道路的建设区域
        Vector3Int currentGridPosition = grid.WorldToCell(currentRoad.transform.position);
        int gameObjectIndex = roadData.GetRepresentationIndex(currentGridPosition);
        if (gameObjectIndex == -1)
            return;

        GameObject newRoad = objectPlacer.ReplaceObjectAt(gameObjectIndex, newRoadType, rotation, structureParent);
        UpdateRoadInfo(newRoad, JudgeSurroundingRoad(newRoad), GetRoadDirection(newRoad));
        
        EventBus.Instance.Trigger(GameEvent.OnStructureChanged, newRoad, false);
        //OnStructureChangedTrigger(newRoad, false);   //添加新道路的建设区域
    }

    #endregion

    #region 更新道路信息
    private void UpdateRoadInfo(GameObject currentRoad, int currentSurroundingRoadCount, RoadDirection roadDirection)
    {
        RoadInfo roadInfo = currentRoad.GetComponent<RoadInfo>();
        roadInfo.roadType = roadType;
        roadInfo.roadPosition = currentRoad.transform.position;
        roadInfo.roadDirection = roadDirection;
        roadInfo.surroundingRoadCount = currentSurroundingRoadCount;
        roadInfo.roadRotation = JudgeRoadRotation(currentRoad, currentSurroundingRoadCount);
        if (!RoadInfoDatabase.ContainsRoadInfo(currentRoad.transform.position))
        {
            RoadInfoDatabase.AddRoadInfo(roadInfo);
        }
        else
        {
            RoadInfoDatabase.ModifyRoadInfo(roadInfo);
        }

    }
    #endregion

    #region 获取当前道路的连通量
    int GetRoadConnectedCount(GameObject currentRoad)
    {
        if(currentRoad == null)
            return 0;
        RoadInfo roadInfo = currentRoad.GetComponent<RoadInfo>();
        return roadInfo.surroundingRoadCount;
    }
    #endregion

    private void OnDestory()
    {
        EventBus.Instance.Unlisten<GameObject>(GameEvent.OnPlaceStructure, GetCurrentRoad);
    }
}
