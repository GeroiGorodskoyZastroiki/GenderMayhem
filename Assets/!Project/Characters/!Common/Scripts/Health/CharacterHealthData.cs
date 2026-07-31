using System;
using UnityEngine;
using Sirenix.OdinInspector;

public interface ICharacterHealthStaticDataRead
{
    public float KnockdownForce { get; }
    public float KnockbackForce { get; }
    public float KnockdownTime { get; }
}

[Serializable]
public class CharacterHealthStaticData : ICharacterHealthStaticDataRead
{
    [field: SerializeField] public float KnockdownForce { get; set; }
    [field: SerializeField] public float KnockbackForce { get; set; }
    [field: SerializeField] public float KnockdownTime { get; set; }
}

[CreateAssetMenu(fileName = "CharacterHealthData", menuName = "Scriptable Objects/Characters/CharacterHealthData")]
public class CharacterHealthDataSO : ScriptableObject
{
    [InlineProperty, HideLabel]
    public CharacterHealthStaticData Data = new();
}

public interface ICharacterHealthDataRead
{
    public bool Invulnerable { get; }
    public bool IsDead { get; }
    public bool IsUnconscious { get; }
    public bool IsAttackedFromFront { get; }
    public bool IsAlive { get; }
    public Action Died { get; }
    public Action BecameUnconscious { get; }
    public Action Knocked { get; }
    public Action StoodUp { get; }
}

[Serializable]
public class CharacterHealthData : ICharacterHealthDataRead
{
    [field: SerializeField] public bool Invulnerable { get; set; }
    [HideInInspector] public bool IsDead { get; set; }
    [HideInInspector] public bool IsUnconscious { get; set; }
    [HideInInspector] public bool IsAttackedFromFront { get; set; }
    public bool IsAlive => !(IsDead || IsUnconscious);
    [HideInInspector] public Action Died { get; set; }
    [HideInInspector] public Action BecameUnconscious { get; set; }
    [HideInInspector] public Action Knocked { get; set; }
    [HideInInspector] public Action StoodUp { get; set; }
}