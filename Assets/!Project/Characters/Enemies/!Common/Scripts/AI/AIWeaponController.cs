using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class AIWeaponController : MonoBehaviour
{
    #region Values
    public float MeleeAttackDelay;
    [HideInInspector] public UnityEvent Used, UseCanceled, AltUsed;
    private Coroutine _tryAttackCoroutine;
    #endregion

    #region References
    [HideInInspector] public AIBehaviour AI;
    #endregion

    private void Start()
    {
        AddListeners();
    }

    private void AddListeners()
    {
        Used.AddListener(AI.Agent.StateController.OnUsed);

        AI.Detection.TargetGameObjectDetected += (targetType) => { if (targetType == AITarget.VisionPlayer) _tryAttackCoroutine = StartCoroutine(TryAttack()); if (targetType == AITarget.VisionWeapon) StartCoroutine(TryPickUp());};
        AI.Detection.TargetGameObjectLost += () => { if (_tryAttackCoroutine != null) StopCoroutine(_tryAttackCoroutine); };
        AI.Detection.TargetGameObjectLost += CancelAttack;

        AI.Agent.ItemManager.ItemPickedUp += () => { if (AI.Agent.ItemManager.Item.GetComponent<Gun>() is { } gun)
            gun.AmmoIsOut += () => Reload(); };
        //неправильно
        //AI.Agent.ItemManager.ItemThrowed += () => { if (AI.Agent.ItemManager.Item is Gun gun) gun.AmmoIsOut -= () => AI.Agent.ItemManager.Item.EventsGroup.InvokeSpecificEvents(WeaponAction.Reload); };

        if (AI.Agent.ItemManager.Item.GetComponent<Gun>() is { } currentGun)
            currentGun.AmmoIsOut += () => Reload();
    }

    private void Reload() =>
        AI.Agent.ItemManager.Item.EventsGroup.InvokeSpecificEvents(WeaponAction.Reload);

    private IEnumerator TryPickUp()
    {
        while (true)
        {
            AI.Agent.ItemManager.PickUp();
            var melee = AI.Agent.ItemManager.Item.GetComponent<Melee>();
            if (melee == null || melee.Data.Id != WeaponId.Fists) yield break;
            yield return null;
        }
    }

    private IEnumerator TryAttack()
    {
        while (true && AI.Agent.ItemManager.Item)
        {
            var item = AI.Agent.ItemManager.Item;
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
        if (AI.Agent.WeaponController.IsCooldown) return;
        if (AI.Agent.ItemManager.Item.EventsGroup.InvokeSpecificEvents(ItemAction.Use))
            Used.Invoke();
    }

    private void CancelAttack()
    {
        if (_tryAttackCoroutine != null) StopCoroutine(_tryAttackCoroutine);
        if (AI.Agent.ItemManager.Item.EventsGroup.InvokeSpecificEvents(ItemAction.UseCanceled))
            UseCanceled.Invoke();
    }
}
