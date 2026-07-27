using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/Items/ItemData")]
public class ItemDataSO : ScriptableObject
{
    [Tooltip("Звук подбора предмета")]
    public AudioClip PickUpSound;

    [Tooltip("Звук выброса предмета")]
    public AudioClip ThrowSound;
}
