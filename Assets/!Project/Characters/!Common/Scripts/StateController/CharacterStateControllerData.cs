using Sirenix.OdinInspector;
using System;
using UnityEngine;

public interface ICharacterStateControllerDataRead
{
    public CharacterStateId StateId { get; }
    public WeaponId WeaponId { get; }
    public PolygonCollider2D TorsoCollider { get; }
    public PolygonCollider2D AttackCollider { get; }
    public PolygonCollider2D AvoidCollider { get; }
    public Transform WeaponPoint { get; }
}

[Serializable]
public class CharacterStateControllerData : ICharacterStateControllerDataRead
{
    [ReadOnly] public CharacterStateId StateId { get; set; }
    [ReadOnly] public WeaponId WeaponId { get; set; }
    [field: SerializeField] public PolygonCollider2D TorsoCollider { get; set; }
    [field: SerializeField] public PolygonCollider2D AttackCollider { get; set; }
    [field: SerializeField] public PolygonCollider2D AvoidCollider { get; set; }
    [field: SerializeField] public Transform WeaponPoint { get; set; }
}