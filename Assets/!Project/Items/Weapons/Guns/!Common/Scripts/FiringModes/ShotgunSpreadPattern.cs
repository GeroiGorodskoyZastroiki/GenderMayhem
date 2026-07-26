using UnityEngine;

public class ShotgunSpreadPattern : MonoBehaviour, IFiringPattern
{
    [Min(1)] public int ShotCount = 10;

    public void Fire(Gun gun)
    {
        for (int i = 0; i < ShotCount; i++)
            gun.SpawnBullet();
    }

    public void AltFire(Gun gun)
    {
        // У дробовика нет альтернативной стрельбы
    }

    public void StopFire(Gun gun)
    {
        // Дробовик не требует остановки
    }
}
