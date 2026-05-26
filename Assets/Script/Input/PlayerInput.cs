using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.InputSystem.Interactions;


[CreateAssetMenu(menuName = "Player Input")]
public class PlayerInput : ScriptableObject, InputActions.IGameplayActions
{
    public event UnityAction<Vector3> onMove = delegate { };
    public event UnityAction onStopMove = delegate { };
    public event UnityAction onViewHold = delegate { };
    public event UnityAction onStopViewHold = delegate { };
    public event UnityAction<float> onScroll = delegate { };
    public event UnityAction onStopScroll = delegate { };
    public event UnityAction onConfirm = delegate { };
    public event UnityAction onCancel = delegate { };
    public event UnityAction onTurn = delegate { };



    IMouseInputPlayer mouseInputPlayer;
    InputActions inputActions;

    void OnEnable()
    {
        inputActions = new InputActions();

        inputActions.Gameplay.SetCallbacks(this);
    }

    void OnDisable()
    {
        DisableAllInput();
    }


    public void SwitchToGameplay() => SwitchActionMap(inputActions.Gameplay);
    public void DisableAllInput() => inputActions.Disable();

    void SwitchActionMap(InputActionMap actionMap)
    {
        inputActions.Disable();
        actionMap.Enable();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (onMove != null)
            {
                onMove(context.ReadValue<Vector3>());
            }
        }

        if (context.canceled)
        {
            if (onStopMove != null)
            {
                onStopMove();
            }
        }
    }

    public void OnView(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if(context.interaction is HoldInteraction)
            {
                if (onViewHold != null)
                {
                    onViewHold();
                }
            }
        }

        if (context.canceled)
        {
            if (onStopViewHold != null)
            {
                onStopViewHold();
            }
        }
    }

    public void OnScroll(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            if (onScroll != null)
            {
                onScroll(context.ReadValue<float>());
            }
        }

        if(context.canceled)
        {
            if (onStopScroll != null)
            {
                onStopScroll();
            }
        }
    }

    public void OnConfirm(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            if (onConfirm != null)
            {
                onConfirm();
            }
        }
    }

    public void OnCancel(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            if (onCancel != null)
            {
                onCancel();
            }
        }
    }

    public void OnTurn(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            if (onTurn != null)
            {
                onTurn();
            }
        }
    }



}
