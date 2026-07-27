using UnityEngine;

[CreateAssetMenu(fileName = "ItemLayerChangerData", menuName = "Scriptable Objects/Items/ItemLayerChangerData")]
public class ItemLayerChangerDataSO : ScriptableObject
{
    [Tooltip("Минимальная скорость для сна (отключения симуляции физики)")]
    [Min(0f)]
    public float SleepVelocity = 0.1f;

    [Tooltip("Скорость, при которой предмет начинает игнорировать столкновения")]
    [Min(0f)]
    public float IgnoreVelocity = 30f;

    [Tooltip("Слой активного предмета")]
    public int ItemsLayer => LayerMask.NameToLayer("Items");

    [Tooltip("Слой предмета, который игнорирует столкновения")]
    public int IgnoreCollisionsLayer => LayerMask.NameToLayer("Ignore Collisions");
}
