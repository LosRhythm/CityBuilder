# 当前架构的核心问题

## 1. PlacementSystem 是"上帝对象"

`PlacementSystem.cs` 直接持有 8 个引用（InputManager, PlayerInput, PreviewSystem, Grid, ObjectDatabaseSO, BuildingAreaDatabase, BuildingAreaManager, ObjectPlacer），同时承担了状态管理、输入绑定、Tag 字符串判断、邻居查找、道路/建筑分支逻辑等所有职责。任何一个新功能都要修改这个类。

## 2. 硬编码的 ID 分支逻辑

`PlacementState.cs:62-98` 中用 `if (ID == 0)` 判断道路、`if (ID == 1 || ID == 2 || ID == 3 || ID == 4)` 判断建筑。每增加一种对象类型就要改这里的 if-else 链。

## 3. 事件链地狱

事件传递路径是：

```
PlacementSystem.OnPlaceStructure → RoadManager.GetCurrentRoad
PlacementSystem.OnContactBuildingAreaManager → BuildingAreaManager.ModifyEnableToBuildArea
RoadManager.OnStructureChanged → BuildingAreaManager.ModifyEnableToBuildArea
```

一条放置操作经过 3 层事件转发，调试时很难追踪完整流程。

## 4. Tag 字符串耦合

`PlacementSystem.cs:93-96` 和 `BuildingAreaManager.cs` 大量使用 `CompareTag("StraightPath")` 等字符串比较。Tag 拼写错误不会有编译期检查。

## 5. 通过 FindObjectOfType 获取依赖

RoadManager 和 BuildingAreaManager 都通过 `FindObjectOfType<PlacementSystem>()` 再链式调用 `.GetObjectPlacer() / .GetRoadData()` 来获取依赖（`RoadManager.cs:43-58`）。这是典型的"火车残骸"式耦合。

## 6. 静态全局数据库

`RoadInfoDatabase.cs` 是一个纯静态类，相当于全局变量，没有生命周期管理，难以测试。

## 7. 数据与逻辑混杂

`BuildingAreaManager.ModifyEnableToBuildArea` 有约 170 行代码，对每种道路类型 × 每种旋转角度硬编码了可建造区域的位置偏移。这些数据本应配置化。

# 优化方向与设计思想

## 方向一：引入事件总线（Event Bus）替代直接事件链

**对应思想：** Mediator 模式 / 发布-订阅解耦

当前各个 Manager 之间通过直接订阅对方的 C# event 来通信，形成网状依赖。改为通过一个中心化的 EventBus（可以用 ScriptableObject 实现）来发布和监听事件：

```
PlacementSystem → EventBus.Raise("ObjectPlaced", data)
RoadManager 订阅 EventBus.Listen("ObjectPlaced")
BuildingAreaManager 订阅 EventBus.Listen("ObjectPlaced")
```

这样 PlacementSystem 不需要知道 RoadManager 和 BuildingAreaManager 的存在，各模块只需要依赖 EventBus 一个东西。

## 方向二：用策略/多态替代 ID 分支

**对应思想：** Strategy 模式 + 开闭原则

当前 PlacementState 通过 `ID == 0 / ID == 1` 来区分道路和建筑的行为。应该让 ObjectData 携带自己的放置策略：

```csharp
// ObjectData 中增加一个 IPlacementStrategy
public interface IPlacementStrategy
{
    bool CanPlaceAt(Vector3Int gridPos, PlacementContext ctx);
    GameObject ExecutePlace(Vector3Int gridPos, PlacementContext ctx);
}
```

增加新物体类型时只需实现新的 Strategy，不需要修改 PlacementState 的代码——这就是开闭原则（对扩展开放，对修改关闭）。

## 方向三：拆分 PlacementSystem

**对应思想：** 单一职责原则（SRP）

PlacementSystem 至少可以拆分为：

| 拆分后的组件 | 职责 |
| --- | --- |
| PlacementInputHandler | 处理输入绑定、UI 检测 |
| PlacementStateMachine | 管理状态切换（Place/Remove/Idle） |
| PlacementExecutor | 执行实际的放置/移除操作 |
| GridInteractionService | 鼠标位置→网格坐标转换 |

每个类只有一个被修改的理由。

## 方向四：用 ScriptableObject 实现数据驱动

**对应思想：** Data-Driven Design

`BuildingAreaManager.ModifyEnableToBuildArea` 中那 170 行硬编码的位置偏移，应该提取为 ScriptableObject 配置：

```csharp
[CreateAssetMenu]
public class RoadAreaConfigSO : ScriptableObject
{
    public string roadTag;                    // "StraightPath"
    public List<Quaternion> rotations;         // 对应的有效旋转
    public List<AreaOffsetRule> offsetRules;   // 每个旋转对应的偏移规则
}
```

配置数据在 Editor 中可视化编辑，运行时只读取配置，不修改代码。

## 方向五：引入 Service Locator / 轻量 DI

**对应思想：** 依赖注入 / 控制反转

消除 `FindObjectOfType` 和链式 `.GetXxx()` 调用。Unity 中轻量方案是用 ScriptableObject 作为 Service Locator：

```csharp
// 每个 Service 注册为一个 ScriptableObject Asset
[CreateAssetMenu]
public class ObjectPlacerService : ScriptableObject { ... }

// 使用者通过 Inspector 拖入引用，而非运行时查找
```

或者引入 Zenject/Extenject 等成熟的 DI 框架来做构造函数/字段注入。

## 方向六：用 Repository 模式替代静态数据库

**对应思想：** Repository 模式

将 RoadInfoDatabase 从静态类改为可注入的 Repository：

```csharp
public class RoadInfoRepository : ScriptableObject
{
    private Dictionary<Vector3, RoadInfo> roadInfoList = new();
    // CRUD 方法...
}
```

这样做的好处：(1) 生命周期可控，(2) 方便测试时替换为 mock，(3) 支持保存/加载时序列化。

## 方向七：统一的 Grid 数据层

**对应思想：** 分层架构

当前 PlacementSystem 里只创建了 `roadData = new GridData()`，暗示以后建筑也需要自己的层。应该抽象出一个分层的 Grid 数据管理：

```csharp
public class GridLayerManager
{
    GridData roadLayer;
    GridData buildingLayer;
    // 统一查询、冲突检测
}
```

# 优先级建议

如果只选两件事先做，收益最大的是：

1. **引入 EventBus 消除事件链** — 改动面小但立即减少模块间耦合
2. **用策略模式替换 ID 分支** — 这是你后续添加新建筑/新道路类型的最大阻碍

做完这两件事后，拆解 PlacementSystem 和提取数据配置就是水到渠成的了。