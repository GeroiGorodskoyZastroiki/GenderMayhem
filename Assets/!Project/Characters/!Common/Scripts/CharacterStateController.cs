using UnityEngine;
using System;
using Sirenix.OdinInspector;
using System.Collections;

public class CharacterStateController : MonoBehaviour
{
    #region Values
    public CharacterStateId StateId;
    [field: ReadOnly] public WeaponId WeaponId { get; private set; }
    public PolygonCollider2D TorsoCollider;
    public PolygonCollider2D AttackCollider;
    public PolygonCollider2D AvoidCollider;
    public Transform WeaponPoint;
    #endregion

    #region References
    [HideInInspector] public Character Character;
    #endregion

    public void Start()
    {
        SetWeaponId();
        StateId = CharacterStateId.Idle;
        Character.ItemManager.ItemChanged += SetWeaponId;
        Character.WeaponController.CooldownEnded += OnCooldownEnded;
        Character.ItemManager.ItemThrowed += OnItemThrowed;
        Character.AnimatorController.AttackAnimationStarted += time => StartCoroutine(EndAttack(time));
    }

    private void Update()
    {
        var gun = Character.ItemManager.Item.GetComponent<Gun>();
        if (Character.AvoidList.Colliders.Count > 0 || (gun != null && gun.IsReloading))
            StateId = CharacterStateId.Avoid;
        else if (StateId == CharacterStateId.Avoid)
            StateId = CharacterStateId.Idle;
    }

    void SetWeaponId()
    {
        // Id берётся из компонента IWeapon (Gun/Melee), если он есть на предмете.
        var weapon = Character.ItemManager.Item.GetComponent<IWeapon>();
        if (weapon != null)
            WeaponId = weapon.Id;
        else
            throw new ArgumentException($"Item '{Character.ItemManager.Item.GetType().Name}' is not a weapon (no IWeapon component).");
    }

    public void OnAltUsed()
    {
        if (Character.ItemManager.Item.GetComponent<Gun>() != null)
            StateId = CharacterStateId.Attack;
    }

    public void OnUsed()
    {
        if (Character.ItemManager.Item.GetComponent<Melee>() != null)
            StateId = CharacterStateId.Attack;
    }

    public void OnItemThrowed() => StateId = CharacterStateId.Idle;

    private void OnCooldownEnded() => StateId = CharacterStateId.Idle;

    private IEnumerator EndAttack(float time)
    {
        yield return new WaitForSeconds(time);
        StateId = CharacterStateId.Idle;
    }
}
