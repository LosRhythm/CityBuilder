using UnityEngine;


/// <summary>
/// 策略执行时的上下文——把策略需要的所有共享依赖打包
/// 避免每个Strategy构造函数都写一长串参数
/// </summary>
public class PlacementContext
{
    public GridData roadData;
    public BuildingAreaDatabase BuildingAreaDatabase;
    public ObjectPlacer objectPlacer;
    public PreviewSystem previewSystem;
    public Grid grid;
    public Transform structureParent;
}

