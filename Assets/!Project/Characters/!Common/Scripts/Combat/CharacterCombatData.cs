using System;
using UnityEngine;

public interface ICharacterCombatDataRead
{
    public bool IsCooldown { get; }
    public float CooldownTime { get; }
    public Action CooldownEnded { get; }
}

[Serializable]
public class CharacterCombatData : ICharacterCombatDataRead
{
    [HideInInspector] public bool IsCooldown { get; set; }
    [HideInInspector] public float CooldownTime { get; set; }
    [HideInInspector] public Action CooldownEnded { get; set; }
}
