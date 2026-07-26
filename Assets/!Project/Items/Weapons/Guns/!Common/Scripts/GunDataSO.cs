using UnityEngine;
using R3;

[CreateAssetMenu(fileName = "NewGunData", menuName = "Scriptable Objects/Items/Weapons/GunData")]
public class GunDataSO : ScriptableObject
{
    #region Base weapon fields
    [Tooltip("Уникальный идентификатор оружия")]
    public WeaponId Id;

    [Tooltip("Дистанция атаки оружия")]
    [Min(0.01f)]
    public float AttackDistance = 2f;

    [Tooltip("Звук базовой атаки (меняется для разных типов оружия)")]
    public AudioClip AttackSound;
    #endregion

    #region Firing settings
    [Tooltip("Звук выстрела")]
    public AudioClip ShotSound;

    [Tooltip("Звук перезарядки")]
    public AudioClip ReloadSound;

    [Tooltip("Максимальный боезапас")]
    public int MaxAmmo = 30;

    [Tooltip("Время между выстрелами в автоматическом режиме")]
    [Min(0.01f)]
    public float CycleTime = 0.1f;

    [Tooltip("Время перезарядки")]
    [Min(0.1f)]
    public float ReloadTime = 2f;

    [Tooltip("Величина разброса пуль (в градусах)")]
    public int Spread = 2;

    [Tooltip("Время вспышки ствола")]
    [Min(0.01f)]
    public float MuzzleFlashTime = 0.05f;
    #endregion

    #region Emitter data
    [Tooltip("Параметры эмиттера звука выстрела")]
    public SoundEmitData ShotSoundEmitData;
    #endregion
}
