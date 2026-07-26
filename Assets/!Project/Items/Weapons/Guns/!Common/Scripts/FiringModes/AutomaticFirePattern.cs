using System.Collections;
using UnityEngine;

public class AutomaticFirePattern : MonoBehaviour, IFiringPattern
{
    private Coroutine _autoFireCoroutine;

    public void Fire(Gun gun)
    {
        gun.SpawnBullet();
        gun.SpawnShell();
    }

    /// <summary>
    /// Альтернативная атака — запускает непрерывную автоматическую стрельбу.
    /// </summary>
    public void AltFire(Gun gun)
    {
        _autoFireCoroutine ??= StartCoroutine(AutoAttack(gun));
    }

    public void StopFire(Gun gun)
    {
        if (_autoFireCoroutine != null)
        {
            StopCoroutine(_autoFireCoroutine);
            _autoFireCoroutine = null;
        }
    }

    private IEnumerator AutoAttack(Gun gun)
    {
        // Цикл стрельбы, пока есть патроны.
        // CycleTime у gun определяет темп.
        while (gun.Ammo.Value > 0)
        {
            // Используем публичный Attack для корректной обработки Shoot/Ammo/Cycle
            gun.Attack();
            yield return new WaitForFixedUpdate();
        }
        _autoFireCoroutine = null;
    }
}
