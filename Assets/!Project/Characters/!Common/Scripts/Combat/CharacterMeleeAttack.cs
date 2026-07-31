using UnityEngine;
using VContainer;

public class CharacterMeleeAttack : MonoBehaviour
{
    [Inject] private ICharacterStateControllerDataRead _stateControllerData;
    // [Inject] private CharacterItemManager _itemManager;

    // private void OnTriggerStay2D(Collider2D other)
    // {
    //     var victimHealth = other.GetComponentInParent<CharacterHealth>();
    //     var victimState = other.GetComponentInParent<CharacterStateController>();

    //     if (victimHealth != null && victimHealth.InstanceData.IsAlive && victimState != null && victimState.DataSO.Data.TorsoCollider == other && _stateControllerData.StateId == CharacterStateId.Attack)
    //     {
    //         var melee = _itemManager.Item.GetComponent<Melee>();
    //         if (melee != null)
    //         {
    //             if (melee.Data.IsLethal) victimHealth.Die(transform.position);
    //             else victimHealth.FallUnconscious(transform.position);
    //         }
    //     }
    // }
}
