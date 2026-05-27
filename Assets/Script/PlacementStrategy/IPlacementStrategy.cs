using UnityEngine;

public interface IPlacementStrategy
{
    /// <summary>
    /// 检查是否可以在指定位置放置结构
    /// </summary>
    bool CanPlaceAt(Vector3Int gridPosition, PlacementContext ctx);

    /// <summary>
    /// 执行放置，返回实例化的GameObject
    /// </summary>
    /// <param name="gridPosition"></param>
    /// <param name="rotation"></param>
    /// <param name="ctx"></param>
    /// <returns>
    /// 实例化的GameObject
    /// </returns>
    GameObject ExecutePlace(Vector3Int gridPosition, Quaternion rotation, PlacementContext ctx);
}