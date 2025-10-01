using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameInput : MonoBehaviour
{
    public static GameInput Ins { get; private set; }
    PlayerInputAction action;
    public event EventHandler OnPauseGame;
    private void Awake()
    {
        if(Ins == null)
        {
            Ins = this;

        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        action = new PlayerInputAction();
        action.Enable();
        action.Player.Pause.performed += Pause_performed;
    }

    private void Pause_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnPauseGame?.Invoke(this, EventArgs.Empty);
    }

    public bool IsUpActionPress()
    {
        return action.Player.Up.IsPressed();
    }
    public bool IsLeftActionPress()
    {
        return action.Player.Left.IsPressed();
    }
    public bool IsRightActionPress()
    {
        return action.Player.Right.IsPressed();    
    }

    private void OnDestroy()
    {
        action.Disable();
    }
    public Vector2 GetInputJoystickNormalized()
    {
        return action.Player.Movement.ReadValue<Vector2>().normalized;
    }
}
