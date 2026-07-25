using UnityEngine;
using UltEvents;
using System;

[Serializable]
public class SpecificEvent<T>
{
    [SerializeReference] public T Value;
    public UltEvent Event;
}
