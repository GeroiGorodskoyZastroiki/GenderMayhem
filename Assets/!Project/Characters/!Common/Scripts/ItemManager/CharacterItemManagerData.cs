using System;
using UnityEngine;
using Sirenix.OdinInspector;

public interface ICharacterItemManagerStaticDataRead
{
    public float PickUpDistance { get; }
    public float ThrowForce { get; }
    public float ThrowTorque { get; }
    public Action ItemChanged { get; }
    public Action ItemPickedUp { get; }
    public Action ItemThrowed { get; }
}

[Serializable]
public class CharacterItemManagerStaticData : ICharacterItemManagerStaticDataRead
{
    [field: SerializeField] public float PickUpDistance { get; set; }
    [field: SerializeField] public float ThrowForce { get; set; }
    [field: SerializeField] public float ThrowTorque { get; set; }
    [HideInInspector] public Action ItemChanged { get; set; }
    [HideInInspector] public Action ItemPickedUp { get; set; }
    [HideInInspector] public Action ItemThrowed { get; set; }
}

[CreateAssetMenu(fileName = "CharacterItemManagerData", menuName = "Scriptable Objects/Characters/CharacterItemManagerData")]
public class CharacterItemManagerStaticDataSO : ScriptableObject
{
    [InlineProperty, HideLabel]
    public CharacterItemManagerStaticData Data = new();
}
