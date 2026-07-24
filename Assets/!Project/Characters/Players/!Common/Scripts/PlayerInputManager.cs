using GenderMayhem.Actions;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour, InputActions.IPlayerActions
{
    #region Values
    [HideInInspector] public UnityEvent Used, UseCanceled, AltUsed;
    public Vector2 MousePosition { get; private set; }
    #endregion

    #region References
    [HideInInspector] public Player Player;
    #endregion

    private InputActions _inputActions;

    void Awake()
    {
        _inputActions = new InputActions();
        _inputActions.Player.AddCallbacks(this);
    }

    void OnEnable()
    {
        _inputActions.Player.Enable();
    }

    void OnDisable()
    {
        _inputActions.Player.Disable();
    }

    void OnDestroy()
    {
        _inputActions.Dispose();
    }

    private void Start() //потом переснести отсюда
    {
        AltUsed.AddListener(Player.StateController.OnAltUsed);
        Used.AddListener(Player.StateController.OnUsed);
    }

    public void OnMove(InputAction.CallbackContext context) =>
        Player.Movement.MovementDirection = context.ReadValue<Vector2>();

    public void OnUse(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (Player.WeaponController.IsCooldown) return;
            if (Player.ItemManager.Item.ActionEventsGroup.InvokeSuitableActions(ItemAction.Use))
                Used.Invoke();
        }
        if (context.canceled)
            if (Player.ItemManager.Item.ActionEventsGroup.InvokeSuitableActions(ItemAction.UseCanceled))
                UseCanceled.Invoke();
    }

    public void OnAltUse(InputAction.CallbackContext context)
    {
        if (context.performed && Player.StateController.StateId == CharacterStateId.Idle)
        {
            if (Player.ItemManager.Item.ActionEventsGroup.InvokeSuitableActions(ItemAction.AltUse))
                AltUsed.Invoke();
        }
    }

    public void OnPickUp(InputAction.CallbackContext context) { }

    public void OnThrow(InputAction.CallbackContext context) { }

    public void OnPickUpThrow(InputAction.CallbackContext context)
    {
        if (context.performed)
            Player.ItemManager.PickUp();
    }

    public void OnFinishOff(InputAction.CallbackContext context) { }

    public void OnAim(InputAction.CallbackContext context) =>
        Player.CamAimController.Aim(context.performed);

    public void OnMousePosition(InputAction.CallbackContext context) =>
        MousePosition = context.ReadValue<Vector2>();

    public void OnPause(InputAction.CallbackContext context) { }
}