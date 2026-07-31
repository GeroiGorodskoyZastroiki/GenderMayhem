using System;
using UnityEngine;

public interface IConcrete2DataRead
{
    public bool Aboba {get; }
}

[Serializable]
public class Concrete2Data : IConcrete2DataRead
{
    [field: SerializeField] public bool Aboba { get; set; }
}

public interface IConcrete2InstanceDataRead
{
    public PolygonCollider2D Collider { get; }
}

[Serializable]
public class Concrete2InstanceData : IConcrete2InstanceDataRead
{
    [field: SerializeField] public PolygonCollider2D Collider { get; set; }
}

