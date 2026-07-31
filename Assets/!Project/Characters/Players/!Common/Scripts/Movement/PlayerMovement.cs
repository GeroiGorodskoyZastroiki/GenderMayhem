using UnityEngine;
using VContainer;

public class PlayerMovement : MonoBehaviour
{
    #region Data
    [field: SerializeField] public PlayerMovementDataSO StaticDataSO {get; private set;}
    [Inject] public PlayerMovementStaticData StaticData { get; private set; }
    [field: SerializeField] public PlayerMovementData Data { get; private set; }
    #endregion

    #region References
    [Inject] private Rigidbody2D _rb;
    [Inject] private IPlayerInputManagerDataRead _inputManagerData;
    [Inject] private CameraAimController _camAimController;
    #endregion

    void FixedUpdate()
    {
        Move();
        Rotate();
    }

    public void Move()
    {
        _rb.AddForce(new Vector2(Data.MovementDirection.x * StaticData.MovementSpeed, Data.MovementDirection.y * StaticData.MovementSpeed) * 1000f, ForceMode2D.Force);
        if (Data.MovementDirection.magnitude == 0)
            _rb.linearVelocity = Vector2.zero;
    }

    void Rotate()
    {
        var targetPosition = Camera.main.ScreenToWorldPoint(new Vector2(_inputManagerData.MousePosition.x, _inputManagerData.MousePosition.y - _camAimController.transform.position.z));
        var targetDirection = (targetPosition - transform.position).normalized;
        var targetRotation = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg;
        _rb.rotation = targetRotation; //забавное поведение с .MoveRotation()
    }
}
