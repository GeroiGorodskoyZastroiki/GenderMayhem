using UnityEngine;

public class SingleShotPattern : MonoBehaviour, IFiringPattern
{
    public void Fire(Gun gun)
    {
        gun.SpawnBullet();
        gun.SpawnShell();
    }

    public void AltFire(Gun gun)
    {
        // У пистолета нет альтернативной стрельбы
    }

    public void StopFire(Gun gun)
    {
        // Одиночная стрельба не требует остановки
    }
}
