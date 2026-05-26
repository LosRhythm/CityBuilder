using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IMouseInputPlayer
{
    /// <summary>
    /// 单击右键
    /// </summary>
    /// <param name="context" ></param>
    void OnRightMouseClick();

    /// <summary>
    /// 按住右键
    /// </summary>
    /// <param name="context" ></param>
    void OnRightMouseHold();

    /// <summary>
    /// 双击右键
    /// </summary>
    /// <param name="context" ></param>
    void OnRightMouseDoubleClick();

    /// <summary>   
    /// 滚动鼠标
    /// </summary>
    /// <param name="context" ></param>
    void OnMouseScroll();
}
