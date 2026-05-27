using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// 事件总线
/// </summary> <summary>
/// 事件总线用于在不同组件之间传递事件
/// </summary>
public class EventBus : PersistentSingleton<EventBus>
{
    // 持久单例模式，确保在场景加载时只创建一个实例
    override protected void Awake()
    {
        base.Awake();
    }

    // 无参事件字典：Key=事件枚举，Value=无参委托
    private static readonly Dictionary<GameEvent, Action> _listeners = new();
    // 有参事件字典：Key=事件枚举，Value=泛型委托(delegate)
    private static readonly Dictionary<GameEvent, Delegate> _listenersWithArg = new();

    #region 无参版本
    /// <summary>
    /// 订阅无参事件
    /// </summary>
    public void Listen(GameEvent evt, Action callback)
    {
        _listeners.TryAdd(evt, null);
        _listeners[evt] += callback;
    }

    /// <summary>
    /// 取消订阅无参事件
    /// </summary>
    public void Unlisten(GameEvent evt, Action callback)
    {
        if(_listeners.ContainsKey(evt))
        {
            _listeners[evt] -= callback;
            if(_listeners[evt] == null)
            {
                _listeners.Remove(evt);
            }
        }
    }

    /// <summary>
    /// 触发无参事件
    /// </summary>
    public void Trigger(GameEvent evt)
    {
        if(_listeners.TryGetValue(evt, out var cb))
        {
            cb?.Invoke();
        }
    }
    #endregion

    #region 有参版本
    /// <summary>
    /// 订阅有参事件
    /// </summary>
    public void Listen<T>(GameEvent evt, Action<T> callback)
    {
        if(_listenersWithArg.TryGetValue(evt, out var existing))
        {
            _listenersWithArg[evt] = Delegate.Combine(existing, callback);
        }
        else
        {
            _listenersWithArg[evt] = callback;
        }
    }

    public void Listen<T, T2>(GameEvent evt, Action<T, T2> callback)
    {
        if(_listenersWithArg.TryGetValue(evt, out var existing))
        {
            _listenersWithArg[evt] = Delegate.Combine(existing, callback);
        }
        else
        {
            _listenersWithArg[evt] = callback;
        }
    }

    /// <summary>
    /// 取消订阅有参事件
    /// </summary>
    public void Unlisten<T>(GameEvent evt, Action<T> callback)
    {
        if(_listenersWithArg.TryGetValue(evt, out var existing))
        {
            var updated = Delegate.Remove(existing, callback);
            if(updated == null)
            {
                _listenersWithArg.Remove(evt);
            }
            else
            {
                _listenersWithArg[evt] = updated;
            }
        }
    }

    public void Unlisten<T, T2>(GameEvent evt, Action<T, T2> callback)
    {
        if(_listenersWithArg.TryGetValue(evt, out var existing))
        {
            var updated = Delegate.Remove(existing, callback);
            if(updated == null)
            {
                _listenersWithArg.Remove(evt);
            }
            else
            {
                _listenersWithArg[evt] = updated;
            }
        }
    }

    /// <summary>
    /// 触发有参事件 (一参数)
    /// </summary>
    public void Trigger<T>(GameEvent evt, T arg)
    {
        if(_listenersWithArg.TryGetValue(evt, out var cb))
        {
            if(cb is Action<T> action)
            {
                action(arg);
            }
        }
    }

    /// <summary>
    /// 触发有参事件 (二参数-不同参数类型)
    /// </summary>
    /// <param name="evt"></param>
    /// <param name="arg1"></param>
    /// <param name="arg2"></param>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="T2"></typeparam>
    public void Trigger<T, T2>(GameEvent evt, T arg1, T2 arg2)
    {
        if(_listenersWithArg.TryGetValue(evt, out var cb))
        {
            if(cb is Action<T, T2> action)
            {
                action(arg1, arg2);
            }
        }
    }

    #endregion

    #region 清理
    void OnApplicationQuit()
    {
        _listeners.Clear();
        _listenersWithArg.Clear();
    }

    void OnDestroy()
    {
        _listeners.Clear();
        _listenersWithArg.Clear();
        Instance = null;
    }

    #endregion
}
