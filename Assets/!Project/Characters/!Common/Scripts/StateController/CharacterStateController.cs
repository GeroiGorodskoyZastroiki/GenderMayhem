using UnityEngine;
using System;
using Sirenix.OdinInspector;
using System.Collections;
using VContainer;

public class CharacterStateController : MonoBehaviour
{
    #region Data
    [field: SerializeField] public CharacterStateControllerData Data { get; private set; }
    #endregion

    #region References
    [Inject] private CharacterItemManager _itemManager;
    [Inject] private CharacterCombatData _combatData;
    [Inject] private ColliderTriggerTagFilter _avoidList;
    [Inject] private CharacterAnimatorController _animatorController;
    #endregion

    public void Start()
    {
        SetWeaponId();
        Data.StateId = CharacterStateId.Idle;
        _itemManager.StaticDataSO.Data.ItemChanged += SetWeaponId;
        _combatData.CooldownEnded += OnCooldownEnded;
        _itemManager.StaticDataSO.Data.ItemThrowed += OnItemThrowed;
        _animatorController.Data.AttackAnimationStarted += time => StartCoroutine(EndAttack(time));
    }

    private void Update()
    {
        var gun = _itemManager.Item.GetComponent<Gun>();
        if (_avoidList.Colliders.Count > 0 || (gun != null && gun.IsReloading))
            Data.StateId = CharacterStateId.Avoid;
        else if (Data.StateId == CharacterStateId.Avoid)
            Data.StateId = CharacterStateId.Idle;
    }

    void SetWeaponId()
    {
        var weapon = _itemManager.Item.GetComponent<IWeapon>();
        if (weapon != null)
            Data.WeaponId = weapon.Id;
        else
            throw new ArgumentException($"Item '{_itemManager.Item.GetType().Name}' is not a weapon (no IWeapon component).");
    }

    public void OnAltUsed()
    {
        if (_itemManager.Item.GetComponent<Gun>() != null)
            Data.StateId = CharacterStateId.Attack;
    }

    public void OnUsed()
    {
        if (_itemManager.Item.GetComponent<Melee>() != null)
            Data.StateId = CharacterStateId.Attack;
    }

    public void OnItemThrowed() => Data.StateId = CharacterStateId.Idle;

    private void OnCooldownEnded() => Data.StateId = CharacterStateId.Idle;

    private IEnumerator EndAttack(float time)
    {
        yield return new WaitForSeconds(time);
        Data.StateId = CharacterStateId.Idle;
    }
}
