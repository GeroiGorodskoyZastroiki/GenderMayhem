public class Player : Character
{
    public PlayerInputManager InputManager { get; private set; }
    public PlayerMovement Movement { get; private set; }
    public CameraAimController CamAimController { get; private set; }
    public CameraShakeController CamShakeController { get; private set; }

    new void Awake()
    {
        base.Awake();
        InputManager = GetComponent<PlayerInputManager>();
        Movement = GetComponent<PlayerMovement>();
        CamAimController = transform.root.GetComponentInChildren<CameraAimController>();
        CamShakeController = transform.root.GetComponentInChildren<CameraShakeController>();

        Movement.Player = InputManager.Player = this;
        Health.Character = this;
    }
}