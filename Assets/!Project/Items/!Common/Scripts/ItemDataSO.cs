using UnityEngine;

[CreateAssetMenu(fileName = "NewItemData", menuName = "Scriptable Objects/Items/ItemData")]
public class ItemDataSO : ScriptableObject
{
    [Tooltip("Звук подбора предмета")]
    public AudioClip PickUpSound;

    [Tooltip("Звук выброса предмета")]
    public AudioClip ThrowSound;
}
