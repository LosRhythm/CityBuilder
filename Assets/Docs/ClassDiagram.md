@startuml CityBuildingGameClassDiagram
title 城市建造游戏类图

skinparam backgroundColor #FEFEFE
skinparam handwritten false
skinparam defaultFontSize 12

' 接口定义
interface IBuildingState {
    +EndState()
    +OnAction(Vector3Int, Quaternion, Transform): GameObject
    +UpdateState(Vector3Int, Quaternion)
}

interface IPlacementStrategy {
    +CanPlaceAt(Vector3Int, PlacementContext): bool
    +ExecutePlacement(Vector3Int, Quaternion, PlacementContext): GameObject
}

interface IMouseInputPlayer {
    +OnRightMouseClick()
    +OnRightMouseHold()
}

' 枚举定义
enum ObjectType {
    Road
    Building
}

enum GameEvent {
    OnPlaceStructure
    OnContactBuildingAreaManager
    OnEnableToBuildAreaChanged
    OnStructureChanged
    OnConfirm
    OnCancel
    OnTurn
}

enum BuildingType {
    LowCommercial
    HighCommercial
    Industrial
    Residential
}

enum RoadDirection {
    Vertical
    Horizontal
    All
    None
}

' GridBuildingSystem 模块类
class PlacementSystem <<MonoBehaviour>> {
    -InputManager inputManager
    -PreviewSystem previewSystem
    -Grid grid
    -GridData roadData
    -GridData buildingData
    -BuildingAreaDatabase BuildingAreaDatabase
    +StartPlacement(ObjectData)
    +StartRemoving()
}

class PlacementExecutor <<MonoBehaviour>> {
    -PlacementStateMachine placementStateMachine
    -GridInteractionService gridInteractionService
    -PreviewSystem previewSystem
    +ExecutePlace()
    +CancelPlacement()
    +ExecuteTurn()
}

class PlacementStateMachine <<MonoBehaviour>> {
    -IBuildingState currentState
    -Quaternion currentRotation
    +SetState(IBuildingState)
    +Rotate()
}

class PlacementInputHandler <<MonoBehaviour>> {
    -PlayerInput playerInput
    +ListenInput()
}

class GridInteractionService <<MonoBehaviour>> {
    -InputManager inputManager
    -Grid grid
    +GetGridPosition(): Vector3Int
}

class PlacementState {
    -ObjectData objectData
    -IPlacementStrategy strategy
    -PlacementContext ctx
    -PreviewSystem previewSystem
}

class RemovingState {
    -int gameObjectIndex
    -Grid grid
    -PreviewSystem previewSystem
    -GridData roadData
    -GridData buildingData
}

class BuildingPlacementStrategy {
    -ObjectData objectData
    -Vector3 offset
}

class RoadPlacementStrategy {
    -ObjectData objectData
    -Vector3 offset
}

class PlacementContext {
    +GridData roadData
    +BuildingAreaDatabase BuildingAreaDatabase
    +ObjectPlacer objectPlacer
    +PreviewSystem previewSystem
    +Grid grid
}

class ObjectData {
    +string Name
    +int ID
    +ObjectType Type
    +Vector2Int Size
    +GameObject Prefab
}

class GridData {
    -Dictionary<Vector3Int, PlacementData> placementObjects
    +AddObjectAt(Vector3Int, Vector2Int, int, int, Quaternion)
    +RemoveObjectAt(Vector3Int)
    +CanPlaceAt(Vector3Int, Vector2Int): bool
}

class ObjectPlacer <<MonoBehaviour>> {
    -List<GameObject> placedGameObject
    -Dictionary<Vector3, GameObject> placedGameObjectPosition
    +PlacedObject(GameObject, Vector3Int, Vector3, Quaternion, Transform): int
    +RemoveObject(int): GameObject
}

class PreviewSystem <<MonoBehaviour>> {
    -float previewYOffset
    -GameObject cellIndicator
    -GameObject previewObject
    +StartPreview(GameObject, Material)
    +StopPreview()
    +UpdatePosition(Vector3)
    +UpdateRotation(Quaternion)
}

class PlacementData {
    +int ID
    +Vector2Int Size
    +int PlacedObjectIndex
    +Quaternion Rotation
}

' Building 模块类
class BuildingAreaDatabase <<MonoBehaviour>> {
    +CanBuildAt(Vector3, Vector2Int): bool
    +CalculateBuildingArea(Vector3, Vector2Int): List<Vector3>
}

class BuildingAreaManager <<MonoBehaviour>> {
    -BuildingAreaDatabase buildingAreaDatabase
    +ModifyEnableToBuildArea(GameObject, bool)
}

class BuildingInfo {
}

' Road 模块类
class RoadManager <<MonoBehaviour>> {
    -RoadInfoDatabase roadInfoDatabase
    +GetCurrentRoad(GameObject)
    +UpdateRoadConnections()
}

class RoadInfo {
    -Vector3Int position
    -RoadDirection direction
}

class RoadInfoDatabase {
}

' Input 模块类
class InputManager <<MonoBehaviour>> {
    -PlayerInput playerInput
    +GetMouseWorldPosition(): Vector3
}

class PlayerInput <<MonoBehaviour>> {
}

' Camera 模块类
class CameraController <<MonoBehaviour>> {
    -Transform cameraTransform
    -float moveSpeed
    +Move(Vector2)
    +Rotate(float)
    +Zoom(float)
}

class ViewportLimitation <<MonoBehaviour>> {
}

' System Models 模块类
class EventBus {
    <<Singleton>>
    +Trigger<T>(GameEvent, T)
    +Listen<T>(GameEvent, Action<T>)
    +Unlisten<T>(GameEvent, Action<T>)
}

class PersistentSingleton<T> {
    <<abstract>>
    +Instance: T
}

class Singleton<T> {
    <<abstract>>
    +Instance: T
}

' 接口实现关系
PlacementState ..|> IBuildingState
RemovingState ..|> IBuildingState
BuildingPlacementStrategy ..|> IPlacementStrategy
RoadPlacementStrategy ..|> IPlacementStrategy

' 继承关系
EventBus --|> PersistentSingleton

' 组合关系
PlacementStateMachine *-- IBuildingState : contains
PlacementState *-- IPlacementStrategy : uses

' 关联关系
PlacementExecutor --> PlacementStateMachine
PlacementExecutor --> GridInteractionService
PlacementExecutor --> PreviewSystem
PlacementSystem --> InputManager
PlacementSystem --> PreviewSystem
PlacementSystem --> GridData
PlacementSystem --> BuildingAreaDatabase
PlacementContext --> GridData
PlacementContext --> BuildingAreaDatabase
PlacementContext --> ObjectPlacer
PlacementContext --> PreviewSystem
BuildingAreaManager --> BuildingAreaDatabase
RoadManager --> RoadInfoDatabase
InputManager --> PlayerInput

' 依赖关系
PlacementExecutor --> EventBus : triggers/listens
BuildingAreaManager --> EventBus : listens
RoadManager --> EventBus : listens
PlacementInputHandler --> EventBus : triggers

@enduml