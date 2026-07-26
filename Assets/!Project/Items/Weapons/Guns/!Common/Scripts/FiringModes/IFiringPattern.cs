using System.Collections;

public interface IFiringPattern
{
    void Fire(Gun gun);
    void AltFire(Gun gun);
    void StopFire(Gun gun);
}
