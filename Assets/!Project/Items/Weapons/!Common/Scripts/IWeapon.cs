public interface IWeapon
{
    WeaponId Id { get; }
    float AttackDistance { get; }
    Item Item { get; }
}
