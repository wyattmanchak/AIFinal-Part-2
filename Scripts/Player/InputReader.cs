using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "InputReader", menuName = "Scriptable Objects/InputReader")]
public class InputReader : ScriptableObject, PlayerControls.IPlayerActions
{
    public event UnityAction<Vector2> MoveEvent;
    public event UnityAction<Vector2> LookEvent;
    public event UnityAction<float> JumpEvent;
    public event UnityAction FireEvent;
    public event UnityAction RocketFireEvent;

    private PlayerControls _playerActions;

    public void Initilize() // OnEnable was not being called once again so I had to manually initilize from the player movement script
    {
        if (_playerActions == null)
        {
            _playerActions = new PlayerControls();
            _playerActions.Player.SetCallbacks(this);
        }

        _playerActions.Player.Enable();
    }

    private void OnDisable()
    {
        try
        {
            _playerActions.Player.Disable();
        }
        catch
        {
            Debug.Log("PlayerNotInitilized");
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.performed || context.canceled)
            MoveEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        if (context.performed || context.canceled)
            LookEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed || context.canceled)
            JumpEvent?.Invoke(context.ReadValue<float>());
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        if (context.performed)
            FireEvent.Invoke();
    }

    public void OnRocketFire(InputAction.CallbackContext context)
    {
        if (context.performed)
            RocketFireEvent.Invoke();
    }
}
