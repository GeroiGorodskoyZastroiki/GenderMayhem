using UnityEngine;
using Sirenix.OdinInspector;

[CreateAssetMenu(fileName = "Aboba", menuName = "Scriptable Objects/Aboba")]
public class Concrete2DataSO : ScriptableObject
{
    [InlineProperty, HideLabel]
    public Concrete2Data Data = new();
}
