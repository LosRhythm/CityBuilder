using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingAreaManager : MonoBehaviour
{
    [SerializeField] private BuildingAreaDatabase buildingAreaDatabase;

    [Header("Data-Driven Config")]
    [SerializeField] private List<RoadAreaConfigSO> roadAreaConfigs;    // 拖入所有道路配置

    void Start()
    {
        EventBus.Instance.Listen<GameObject, bool>(GameEvent.OnContactBuildingAreaManager, ModifyEnableToBuildArea);
        EventBus.Instance.Listen<GameObject, bool>(GameEvent.OnStructureChanged, ModifyEnableToBuildArea);
    }

    //根据道路的位置，方向，判断道路的类型，添加到可建造区域中
    //一单位长度的道路，对应可建造区域的两个位置，大小为1*2
    private void ModifyEnableToBuildArea(GameObject roadObject, bool isRemoving)
    {
        RoadInfo info = roadObject.GetComponent<RoadInfo>();
        if(info == null)
            return;
        
        RoadAreaConfigSO config = FindConfig(info.roadType);
        if(config == null)
            return;

        float yRot = Mathf.Round(roadObject.transform.rotation.eulerAngles.y);
        RoadRotationEntry entry = config.rotationEntries.Find(entry => entry.yRotations.Contains(yRot));
        if(entry == null)
            return;

        foreach(var rule in entry.offsetRules)
        {
            ApplyOffsetRule(roadObject.transform.position, rule, isRemoving);
        }

    }

    private void ApplyOffsetRule(Vector3 origin, AreaOffsetRule rule, bool isRemoving)
    {
        Vector3 dir = rule.direction;
        for(int i = 1; i<=rule.cellCount; i++)
        {
            Vector3 pos = origin + dir * i;
            if(isRemoving == false)
                buildingAreaDatabase.AddEnableToBuildArea(pos);
            else
                buildingAreaDatabase.RemoveEnableToBuildArea(pos);
        }
    }

    private RoadAreaConfigSO FindConfig(RoadType roadType)
    {
        return roadAreaConfigs.Find(config => config.roadType == roadType);
    }

    private void OnDestroy()
    {
        EventBus.Instance.Unlisten<GameObject, bool>(GameEvent.OnStructureChanged, ModifyEnableToBuildArea);
        EventBus.Instance.Unlisten<GameObject, bool>(GameEvent.OnContactBuildingAreaManager, ModifyEnableToBuildArea);
    }



}
