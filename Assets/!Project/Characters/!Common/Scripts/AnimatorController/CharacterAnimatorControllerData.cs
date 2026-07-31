using System;
using UnityEngine;

public interface ICharacterAnimatorControllerDataRead
{
    public Action<float> AttackAnimationStarted { get; }
}

[Serializable]
public class CharacterAnimatorControllerData : ICharacterAnimatorControllerDataRead
{
    [HideInInspector] public Action<float> AttackAnimationStarted { get; set; }
}
