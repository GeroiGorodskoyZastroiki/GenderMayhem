using UnityEngine;
using System.Collections;
using VContainer;

public class CharacterCombat : MonoBehaviour
{
    [Inject] public CharacterCombatData Data { get; private set; }
    [Inject] private CharacterItemManager _itemManager;

    private void Start()
    {
        _itemManager.StaticData.ItemChanged += () => Data.IsCooldown = false;
        _itemManager.StaticData.ItemChanged += SubscribeOnAttack;
        SubscribeOnAttack();
    }

    void SubscribeOnAttack()
    {
        var melee = _itemManager.Item.GetComponent<Melee>();
        if (melee != null)
        {
            melee.Attacked.RemoveListener(StartCooldown);
            melee.Attacked.AddListener(StartCooldown);
            Data.CooldownTime = melee.Data.CooldownTime;
        }
        else Data.CooldownTime = 0;
    }

    void StartCooldown() => StartCoroutine(Cooldown());

    IEnumerator Cooldown()
    {
        Data.IsCooldown = true;
        yield return new WaitForSeconds(Data.CooldownTime);
        Data.IsCooldown = false;
        Data.CooldownEnded?.Invoke();
    }
}
