using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using VContainer;

public class PlayerInputManager : MonoBehaviour, InputActions.IPlayerActions
{
    #region Data
    [field: SerializeField] public PlayerInputManagerData Data { get; private set; }
    [HideInInspector] public UnityEvent Used, UseCanceled, AltUsed;
    private InputActions _inputActions;
    #endregion

    #region References
    [Inject] private CharacterStateController _stateController;
    [Inject] private PlayerMovementData _movement;
    [Inject] private CharacterCombatData _combatData;
    [Inject] private CharacterItemManager _itemManager;
    [Inject] private CameraAimController _camAimController;
    #endregion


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
        AltUsed.AddListener(_stateController.OnAltUsed);
        Used.AddListener(_stateController.OnUsed);
    }

    public void OnMove(InputAction.CallbackContext context) =>
        _movement.MovementDirection = context.ReadValue<Vector2>();

    public void OnUse(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (_combatData.IsCooldown) return;
            if (_itemManager.Item.EventsGroup.InvokeSpecificEvents(ItemAction.Use))
                Used.Invoke();
        }
        if (context.canceled)
            if (_itemManager.Item.EventsGroup.InvokeSpecificEvents(ItemAction.UseCanceled))
                UseCanceled.Invoke();
    }

    public void OnAltUse(InputAction.CallbackContext context)
    {
        if (context.performed && _stateController.Data.StateId == CharacterStateId.Idle)
            if (_itemManager.Item.EventsGroup.InvokeSpecificEvents(ItemAction.AltUse))
                AltUsed.Invoke();
    }

    public void OnPickUp(InputAction.CallbackContext context) { }

    public void OnThrow(InputAction.CallbackContext context) { }

    public void OnPickUpThrow(InputAction.CallbackContext context)
    {
        if (context.performed)
            _itemManager.PickUp();
    }

    public void OnFinishOff(InputAction.CallbackContext context) { }

    public void OnAim(InputAction.CallbackContext context) =>
        _camAimController.Aim(context.performed);

    public void OnMousePosition(InputAction.CallbackContext context) =>
        Data.MousePosition = context.ReadValue<Vector2>();

    public void OnPause(InputAction.CallbackContext context) { }
}