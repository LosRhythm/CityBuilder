using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 处理输入绑定，UI检测
/// </summary>
public class PlacementInputHandler : MonoBehaviour
{
    [SerializeField] PlayerInput playerInput;

    public void ListenInput()
    {
        playerInput.onConfirm += OnConfirm;
        playerInput.onCancel += OnCancel;
        playerInput.onTurn += OnTurn;
    }

    public void UnlistenInput()
    {
        playerInput.onConfirm -= OnConfirm;
        playerInput.onCancel -= OnCancel;
        playerInput.onTurn -= OnTurn;
    }

    private void OnConfirm()
    {
        EventBus.Instance.Trigger(GameEvent.OnConfirm);
    }

    private void OnCancel()
    {
        EventBus.Instance.Trigger(GameEvent.OnCancel);
    }
    
    private void OnTurn()
    {
        EventBus.Instance.Trigger(GameEvent.OnTurn);
    }
    
}
