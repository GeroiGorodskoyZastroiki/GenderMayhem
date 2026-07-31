using UnityEngine;
using System.Collections;
using System;
using Sirenix.OdinInspector;
using UnityEditor;
using VContainer;

public class CharacterItemManager : MonoBehaviour
{
    #region Data
    [field: SerializeField] public CharacterItemManagerStaticDataSO StaticDataSO { get; private set; }
    [Inject] public CharacterItemManagerStaticData StaticData { get; private set; }

    public Coroutine UseRoutine;
    private Coroutine _characterIgnoreCoroutine;

    public Item Item;
    [SerializeField] private Item _fists;
    //[OnValueChanged("SetUpStarterItem"), SerializeField] private GameObject _starterItem;
    #endregion

    #region References
    [Inject] private ICharacterStateControllerDataRead _stateControllerData;
    [Inject] private Rigidbody2D _rb;
    #endregion

    void Awake()
    {
        if (!Item) Item = _fists;
    }

    void Start()
    {
        StaticData.ItemChanged?.Invoke();
        StaticData.ItemPickedUp?.Invoke();
    }

    public GameObject GetTargetItem()
    {
        return GetNearestItem();
    }

    private GameObject GetNearestItem()
    {
        GameObject nearestWeapon = null;
        float nearestDistance = float.MaxValue;

        // Ищем предметы-оружие: Item + компонент IWeapon (Gun/Melee)
        Item[] items = FindObjectsByType<Item>(FindObjectsSortMode.None);
        foreach (Item item in items)
        {
            if (item.GetComponent<IWeapon>() == null) continue; // не оружие
            if (item.transform.parent != null) continue; // уже поднят
            if (Physics2D.Linecast(item.Collider.ClosestPoint(transform.position), transform.position, LayerMask.GetMask("Obstacles")).collider != null) continue;

            float distance = Vector3.Distance(transform.position, item.transform.position);
            if (distance <= StaticData.PickUpDistance && distance < nearestDistance)
            {
                nearestWeapon = item.gameObject;
                nearestDistance = distance;
            }
        }

        return nearestWeapon;
    }

    public void PickUp()
    {
        if (_stateControllerData.StateId == CharacterStateId.Attack) return;

        GameObject targetItem = GetTargetItem();
        if (Item != _fists) Throw();
        if (targetItem == null) return;

        if (_characterIgnoreCoroutine != null) StopCoroutine(_characterIgnoreCoroutine);
        Item = targetItem.GetComponent<Item>();
        Item.SpriteRenderer.enabled = false;
        Item.Rigidbody.IgnoreCollisions(_rb, true);
        Item.Rigidbody.simulated = false;
        Item.transform.parent = _stateControllerData.WeaponPoint;
        Item.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        Item.AudioSource.PlayOneShot(Item.Data.PickUpSound);

        StaticData.ItemChanged?.Invoke();
        StaticData.ItemPickedUp?.Invoke();
    }

    public void Throw()
    {
        if (_stateControllerData.StateId == CharacterStateId.Attack) return;
        if (Item == _fists) return;

        Item.SpriteRenderer.enabled = true;
        _characterIgnoreCoroutine = StartCoroutine(UnIgnoreCharacter(Item));
        Item.Rigidbody.simulated = true;
        Item.transform.SetParent(null, true);
        Item.Rigidbody.AddForce(StaticData.ThrowForce * new Vector2(transform.right.x, transform.right.y).normalized, ForceMode2D.Impulse);
        Item.Rigidbody.AddTorque(StaticData.ThrowTorque, ForceMode2D.Impulse);
        Item.AudioSource.PlayOneShot(Item.Data.ThrowSound);
        Item = _fists;

        StaticData.ItemChanged?.Invoke();
        StaticData.ItemThrowed?.Invoke();
    }

    private IEnumerator UnIgnoreCharacter(Item item)
    {
        yield return new WaitForSeconds(0.5f);
        item.Rigidbody.IgnoreCollisions(_rb, false);
    }

// #if UNITY_EDITOR
//     private void SetUpStarterItem()
//     {
//         if (_starterItem == null) Item = _fists;
//         if (_stateController.WeaponPoint.childCount != 0) DestroyImmediate(_stateController.WeaponPoint.GetChild(0).gameObject);

//         if (_starterItem != null && _starterItem.GetComponent<Item>() != null)
//         {
//             if (!EditorUtility.IsPersistent(_starterItem)) throw new Exception("GameObject must be prefab!");
//             Item = ((GameObject)PrefabUtility.InstantiatePrefab(_starterItem, _stateController.WeaponPoint)).GetComponent<Item>();
//             Item.GetComponent<SpriteRenderer>().enabled = false;
//             Item.GetComponent<Rigidbody2D>().IgnoreCollisions(Item.transform.parent.GetComponentInParent<Rigidbody2D>(), true);
//             Item.GetComponent<Rigidbody2D>().simulated = false;
//         }
//     }
// #endif
}
