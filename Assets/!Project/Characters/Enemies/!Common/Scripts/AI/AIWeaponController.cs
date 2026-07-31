using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using VContainer;

public class AIWeaponController : MonoBehaviour
{
    #region Values
    public float MeleeAttackDelay;
    [HideInInspector] public UnityEvent Used, UseCanceled, AltUsed;
    private Coroutine _tryAttackCoroutine;
    #endregion

    #region References
    [HideInInspector] public AIBehaviour AI;
    private CharacterStateController _stateController;
    private CharacterItemManager _itemManager;
    [Inject] private CharacterCombatData _combatData;
    #endregion

    private void Start()
    {
        _stateController = GetComponentInParent<CharacterStateController>();
        _itemManager = GetComponentInParent<CharacterItemManager>();
        AddListeners();
    }

    private void AddListeners()
    {
        //Used.AddListener(_stateController.OnUsed);

        //AI.Detection.TargetGameObjectDetected += (targetType) => { if (targetType == AITarget.VisionPlayer) _tryAttackCoroutine = StartCoroutine(TryAttack()); if (targetType == AITarget.VisionWeapon) StartCoroutine(TryPickUp());};
        AI.Detection.TargetGameObjectLost += () => { if (_tryAttackCoroutine != null) StopCoroutine(_tryAttackCoroutine); };
        AI.Detection.TargetGameObjectLost += CancelAttack;

        if (_itemManager != null)
        {
            _itemManager.StaticDataSO.Data.ItemPickedUp += () => { if (_itemManager.Item.GetComponent<Gun>() is { } gun)
                gun.AmmoIsOut += () => Reload(); };
            //неправильно
            //_itemManager.ItemThrowed += () => { if (_itemManager.Item is Gun gun) gun.AmmoIsOut -= () => _itemManager.Item.EventsGroup.InvokeSpecificEvents(WeaponAction.Reload); };

            if (_itemManager.Item.GetComponent<Gun>() is { } currentGun)
                currentGun.AmmoIsOut += () => Reload();
        }
    }

    private void Reload() =>
        _itemManager?.Item.EventsGroup.InvokeSpecificEvents(WeaponAction.Reload);

    // private IEnumerator TryPickUp()
    // {
    //     while (true)
    //     {
    //         _itemManager?.PickUp();
    //         var melee = _itemManager?.Item.GetComponent<Melee>();
    //         if (melee == null || melee.Data.Id != WeaponId.Fists) yield break;
    //         yield return null;
    //     }
    // }

    private IEnumerator TryAttack()
    {
        while (true && _itemManager?.Item != null)
        {
            var item = _itemManager.Item;
            if (item.GetComponent<Gun>() != null && AI.Rotation.IsAimed)
                Attack();
            if (item.GetComponent<Melee>() != null &&
                Vector3.Distance(transform.position, AI.Detection.TargetGameObject.transform.position) < AI.NavMeshAgent.stoppingDistance + 5)
            {
                yield return new WaitForSeconds(MeleeAttackDelay);
                Attack();
            }
            yield return null;
        }
    }

    private void Attack()
    {
        if (_combatData.IsCooldown == true) return;
        if (_itemManager?.Item.EventsGroup.InvokeSpecificEvents(ItemAction.Use) == true)
            Used.Invoke();
    }

    private void CancelAttack()
    {
        if (_tryAttackCoroutine != null) StopCoroutine(_tryAttackCoroutine);
        if (_itemManager?.Item.EventsGroup.InvokeSpecificEvents(ItemAction.UseCanceled) == true)
            UseCanceled.Invoke();
    }
}
