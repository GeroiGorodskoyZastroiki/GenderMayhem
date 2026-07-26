using UnityEngine;

[CreateAssetMenu(fileName = "NewMeleeData", menuName = "Scriptable Objects/Items/Weapons/MeleeData")]
public class MeleeDataSO : ScriptableObject
{
    #region Base weapon fields
    [Tooltip("Уникальный идентификатор холодного оружия")]
    public WeaponId Id;

    [Tooltip("Дистанция атаки оружия")]
    [Min(0.01f)]
    public float AttackDistance = 1.5f;

    [Tooltip("Звук атаки")]
    public AudioClip AttackSound;
    #endregion

    #region Melee-specific settings
    [Tooltip("Звук удара по цели")]
    public AudioClip HitSound;

    [Tooltip("Величина данных для эмиттера звука удара")]
    public SoundEmitData HitSoundEmitData;

    [Tooltip("Наносит ли оружие смертельный урон")]
    public bool IsLethal = true;

    [Tooltip("Время перезарядки атаки (с учётом анимации)")]
    [Min(0.1f)]
    public float CooldownTime = 0.5f;
    #endregion
}
