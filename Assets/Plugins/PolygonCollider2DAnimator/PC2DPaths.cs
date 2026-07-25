using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Paths", menuName = "Scriptable Objects/Physics/PC2D/Paths")]
public class PC2DPaths : ScriptableObject
{
    public List<PC2DPathPoints> Paths = new();
}

