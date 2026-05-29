using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RoadRotationEntry
{
    [Tooltip("匹配的Y轴旋转角度列表，例如StraightPath横向：[0,180,-180]")]
    public List<float> yRotations;

    [Tooltip("该旋转角度下，可建造区域的偏移规则")]
    public List<AreaOffsetRule> offsetRules;
}

[CreateAssetMenu(menuName = "RoadAreaConfigSO")]
public class RoadAreaConfigSO : ScriptableObject
{
    public RoadType roadType;
    
    [Tooltip("不同旋转对应的区域规则")]
    public List<RoadRotationEntry> rotationEntries;

}



