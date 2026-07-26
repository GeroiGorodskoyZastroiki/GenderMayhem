using UnityEngine;

public class CharacterMeleeAttack : MonoBehaviour
{
    #region References
    [HideInInspector] public Character Character;
    #endregion

    private void OnTriggerStay2D(Collider2D other)
    {
        var victim = other.GetComponentInParent<Character>();
        if (victim != null && victim.Health.IsAlive && victim.StateController.TorsoCollider == other && Character.StateController.StateId == CharacterStateId.Attack)
        {
            var melee = Character.ItemManager.Item.GetComponent<Melee>();
            if (melee != null)
            {
                if (melee.Data.IsLethal) victim.Health.Die(transform.position);
                else victim.Health.FallUnconscious(transform.position);
            }
        }
    }
}
