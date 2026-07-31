using System;
using UnityEngine;
using Sirenix.OdinInspector;

public interface IPlayerMovementStaticDataRead
{
    public int MovementSpeed { get; }
}

[Serializable]
public class PlayerMovementStaticData : IPlayerMovementStaticDataRead
{
    [field: SerializeField] public int MovementSpeed { get; set; }
}

[CreateAssetMenu(fileName = "PlayerMovementData", menuName = "Scriptable Objects/Characters/Player/PlayerMovementData")]
public class PlayerMovementDataSO : ScriptableObject
{
    [InlineProperty, HideLabel]
    public PlayerMovementStaticData Data = new();
}

public interface IPlayerMovementDataRead
{
    public Vector2 MovementDirection { get; }
}

[Serializable]
public class PlayerMovementData : IPlayerMovementDataRead
{
    [HideInInspector] public Vector2 MovementDirection { get; set; }
}