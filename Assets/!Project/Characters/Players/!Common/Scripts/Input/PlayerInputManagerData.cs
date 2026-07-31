using System;
using UnityEngine;

public interface IPlayerInputManagerDataRead
{
    public Action<Vector2> MousePositionChanged { get; }
    public Vector2 MousePosition { get; }
}

[Serializable]
public class PlayerInputManagerData : IPlayerInputManagerDataRead
{
    [HideInInspector] public Action<Vector2> MousePositionChanged { get; set; }
    [HideInInspector] public Vector2 MousePosition { get; set; }
}
