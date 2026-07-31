using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Item))]
public class Melee : MonoBehaviour, IWeapon
{
    #region References
    public Item Item { get; private set; }
    [SerializeField] private MeleeDataSO _meleeData;
    public MeleeDataSO Data => _meleeData;
    #endregion

    #region Runtime state
    [HideInInspector] public UnityEvent Attacked = new();
    #endregion

    WeaponId IWeapon.Id => Data.Id;
    float IWeapon.AttackDistance => Data.AttackDistance;

    private void Awake() => Item = GetComponent<Item>();

    public void Attack()
    {
        Item.AudioSource.PlayOneShot(Data.AttackSound);
        OnAttacked();
    }

    private void OnAttacked()
    {
        if (GetComponentInParent<PlayerLifetimeScope>() != null) GetComponent<CameraShakeSource>().Shake();
        Attacked.Invoke();
    }
}
