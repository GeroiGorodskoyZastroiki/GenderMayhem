using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using Sirenix.OdinInspector;
using System;
using R3;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Item))]
public class Gun : MonoBehaviour, IWeapon
{
    #region References
    public Item Item { get; private set; }
    [SerializeField] private GunDataSO _gunData;
    public GunDataSO Data => _gunData;
    #endregion

    #region Runtime state
    [HideInInspector] public UnityEvent Attacked = new();
    public SerializableReactiveProperty<int> Ammo;
    public Action AmmoIsOut;
    [ReadOnly] public bool IsCycling = false;
    public bool IsReloading;
    public GunUtilities GunUtilities = new();

    [SerializeField] private MonoBehaviour _firingPatternMB;
    private IFiringPattern _firingPattern;
    #endregion

    WeaponId IWeapon.Id => Data.Id;
    float IWeapon.AttackDistance => Data.AttackDistance;

    private void Awake()
    {
        Item = GetComponent<Item>();

        Ammo = new SerializableReactiveProperty<int>(Data.MaxAmmo);

        Ammo
            .Where(ammo => ammo < 1)
            .Subscribe(_ => AmmoIsOut?.Invoke());
    }

    private void Start()
    {
        GunUtilities.ShellPoint = gameObject.transform.GetChild(0).gameObject;
        GunUtilities.BulletPoint = gameObject.transform.GetChild(1).gameObject;
        GunUtilities.MuzzleFlash = gameObject.transform.GetChild(2).gameObject;

        _firingPattern = _firingPatternMB as IFiringPattern;
        if (_firingPattern == null)
            _firingPattern = GetComponent<IFiringPattern>();
    }

    public void Attack()
    {
        if (Shoot())
            OnAttacked();
    }

    public bool Shoot()
    {
        if (Ammo.Value < 1 || IsCycling) return false;

        Ammo.Value--;
        Fire();
        StartCoroutine(MuzzleFlash());
        Item.AudioSource.PlayOneShot(Data.ShotSound);
        Item.AudioSourceEmitter.NotifyListeners(Data.ShotSoundEmitData);
        StartCoroutine(Cycle());
        return true;
    }

    virtual public void Fire() => _firingPattern?.Fire(this);

    virtual public IEnumerator Cycle()
    {
        IsCycling = true;
        yield return new WaitForSeconds(Data.CycleTime);
        IsCycling = false;
    }

    public void AltAttack()
    {
        _firingPattern?.AltFire(this);
        Item.AudioSource.PlayOneShot(Data.AttackSound);
    }

    public void StopAttack() => _firingPattern?.StopFire(this);

    virtual public IEnumerator Reload()
    {
        yield return new WaitForSeconds(Data.MuzzleFlashTime);
        IsReloading = true;
        Item.AudioSource.PlayOneShot(Data.ReloadSound);
        yield return new WaitForSeconds(Data.ReloadTime);
        IsReloading = false;
        yield return null;
        SpawnMagazine();
        Ammo.Value = Data.MaxAmmo;
    }

    private void OnAttacked()
    {
        if (GetComponentInParent<PlayerLifetimeScope>() != null) GetComponent<CameraShakeSource>().Shake();
        Attacked.Invoke();
    }

    IEnumerator MuzzleFlash()
    {
        GunUtilities.MuzzleFlash.GetComponent<SpriteRenderer>().enabled = true;
        yield return new WaitForSeconds(Data.MuzzleFlashTime);
        GunUtilities.MuzzleFlash.GetComponent<SpriteRenderer>().enabled = false;
    }

    public void SpawnBullet() =>
        Instantiate(GunUtilities.Bullet, GunUtilities.BulletPoint.transform.position, Quaternion.Euler(GunUtilities.BulletPoint.transform.eulerAngles + new Vector3(0, 0, Random.Range(-Data.Spread, Data.Spread))), transform);

    public void SpawnShell() =>
        Instantiate(GunUtilities.Shell, GunUtilities.ShellPoint.transform.position, GunUtilities.ShellPoint.transform.rotation);

    public void SpawnMagazine() =>
        Instantiate(GunUtilities.Magazine, gameObject.transform.position, gameObject.transform.rotation);
}
