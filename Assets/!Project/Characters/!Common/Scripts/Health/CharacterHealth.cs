using UnityEngine;
using Sirenix.OdinInspector;
using System.Collections;
using System;
using VContainer;

public class CharacterHealth : MonoBehaviour
{
    #region Data
    [field: SerializeField] public CharacterHealthDataSO StaticDataSO { get; private set; }
    [Inject] public CharacterHealthStaticData StaticData { get; private set; }
    [field: SerializeField] public CharacterHealthData Data { get; private set; }
    #endregion

    #region References
    [Inject] private Rigidbody2D _rb;
    [Inject] private CharacterBody _body;
    [Inject] private CharacterItemManager _itemManager;
    [Inject] private CharacterCombat _combat;
    [Inject] private ICharacterStateControllerDataRead _stateControllerData;
    #endregion

    void Update()
    {
        _body.Torso.GetComponent<SpriteRenderer>().sortingOrder = Data.IsAlive ? 1 : 0;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        // Коллайдер предмета может быть как collider, так и otherCollider — проверяем оба
        Item item = collision.collider.GetComponentInParent<Item>();
        Collider2D myCollider = collision.otherCollider;

        if (item == null)
        {
            item = collision.otherCollider.GetComponentInParent<Item>();
            myCollider = collision.collider;
        }

        if (item == null) return;
        if (myCollider != _stateControllerData.TorsoCollider) return;
        if (!Data.IsAlive) return;

        var itemRigidbody = item.Rigidbody;
        var lastTouched = item.GetComponent<LastRigidbody>();
        if (itemRigidbody.linearVelocity.magnitude * itemRigidbody.mass > StaticData.KnockdownForce
            && lastTouched != null
            && lastTouched.LastCollidedRigidbody != _rb)
        {
            FallUnconscious(collision.contacts[0].point);
        }
    }

    public virtual void Die(Vector2 point)
    {
        if (Data.Invulnerable) return;

        Debug.Log(gameObject.name + " Died");
        Knockdown(point);
        Data.IsUnconscious = false;
        Data.IsDead = true;
        StopCoroutine(StandUp());
        Data.Died?.Invoke();
    }

    public virtual void FallUnconscious(Vector2 point)
    {
        if (Data.Invulnerable) return;

        Debug.Log(gameObject.name + " Knocked");
        Knockdown(point);
        Data.IsUnconscious = true;
        StartCoroutine(StandUp());
        Data.BecameUnconscious?.Invoke();
    }

    protected virtual void Knockdown(Vector2 point)
    {
        Data.IsAttackedFromFront = Vector3.Distance(transform.position + transform.right, point) < Vector3.Distance(transform.position - transform.right, point);
        _itemManager.Throw();
        _rb.simulated = false;
        ChangeComponentsState(false);
        Data.Knocked?.Invoke();
    }

    protected IEnumerator StandUp()
    {
        yield return new WaitForSeconds(StaticData.KnockdownTime);
        Data.IsUnconscious = false;
        _rb.simulated = true;
        ChangeComponentsState(true);
        Data.StoodUp?.Invoke();
    }
    
    protected virtual void ChangeComponentsState(bool state)
    {
        // Character больше не существует, отключаем конкретные компоненты
        _combat.enabled = state;
        // PlayerHealth и EnemyHealth могут переопределять этот метод для своих компонентов
    }

//---
    // private void RemoveComponents()
    // {
    //     // Component[] components = GetComponents<Component>();
    //     // foreach (Component component in components)
    //     // {
    //     //     if (component is Transform || component is SpriteRenderer || component is Animator)
    //     //         continue;

    //     //     Destroy(component);
    //     // }

    //     foreach (Transform child in transform)
    //     {
    //         if (!child.TryGetComponent<SpriteRenderer>(out _) && !child.TryGetComponent<Animator>(out _))
    //         {
    //             Destroy(child.gameObject);
    //             continue;
    //         }

    //         Component[] childComponents = child.GetComponents<Component>();
    //         foreach (Component component in childComponents)
    //             if (!(component is Transform) && !(component is SpriteRenderer) && !(component is Animator))
    //                 Destroy(component);
    //     }

    //     Component[] components = GetComponents<Component>();
    //     foreach (Component component in components)
    //         if (!(component is Transform) && !(component is SpriteRenderer) && !(component is Animator))
    //             Destroy(component);
    // }

    // protected void HandleImpact(Vector2 direction, Vector2 impactPoint) //заменить на Collision
    // {
    //     // Определяем направление "вперед" персонажа (transform.right)
    //     Vector2 forwardDirection = transform.right;

    //     // Вектор от позиции персонажа к точке удара
    //     Vector2 toImpactPoint = (impactPoint - (Vector2)transform.position).normalized;

    //     // Определяем, находится ли точка удара спереди или сзади
    //     float dotProduct = Vector2.Dot(forwardDirection, toImpactPoint);

    //     if (dotProduct > 0)
    //     {
    //         // Точка удара спереди - выполняем первое действие
    //         Debug.Log("Impact from the front");
    //         // Здесь может быть ваша логика для фронтального удара
    //     }
    //     else
    //     {
    //         // Точка удара сзади - выполняем второе действие
    //         Debug.Log("Impact from the back");
    //         // Здесь может быть ваша логика для удара в спину
    //     }

    //     // Поворачиваем персонажа в зависимости от направления direction
    //     // Сравниваем угол между текущим направлением и новым direction
    //     float angle = Vector2.SignedAngle(forwardDirection, direction);

    //     // Если угол больше 90 градусов, поворачиваем в противоположную сторону
    //     if (Mathf.Abs(angle) > 90f)
    //     {
    //         transform.right = -direction.normalized;
    //     }
    //     else
    //     {
    //         transform.right = direction.normalized;
    //     }
    // }

    // public void ApplyKnockback(Vector2 projectileDirection, Vector2 collisionNormal)
    // {
    //     //if (_isKnockbackActive) return;

    //     // Вычисляем направление отбрасывания
    //     Vector2 knockbackDirection = CalculateKnockbackDirection(projectileDirection, collisionNormal);

    //     // Применяем силу
    //     Character.Rigidbody.linearVelocity = Vector2.zero; // Сбрасываем текущую скорость
    //     Debug.Log(knockbackDirection * KnockbackForce);
    //     Character.Rigidbody.AddForce(knockbackDirection * KnockbackForce, ForceMode2D.Impulse);

    //     // Запускаем таймер
    //     //_isKnockbackActive = true;
    //     //_knockbackTimer = knockbackDuration;
    // }

    // // Вычисляем направление отбрасывания на основе направления предмета и нормали
    // private Vector2 CalculateKnockbackDirection(Vector2 projectileDirection, Vector2 collisionNormal)
    // {
    //     // Отражаем направление полёта предмета от нормали поверхности
    //     Vector2 reflectedDirection = Vector2.Reflect(projectileDirection.normalized, collisionNormal.normalized);

    //     // Добавляем немного "вверх" для визуального эффекта
    //     //reflectedDirection += Vector2.up * 0.3f;

    //     // Нормализуем итоговый вектор
    //     return reflectedDirection.normalized;
    // }

    // private void RotateInstantlyTowards(Vector2 targetPoint)
    // {
    //     Vector2 direction = targetPoint - (Vector2)transform.position;
    //     float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    //     transform.rotation = Quaternion.Euler(0, 0, angle);
    // }
}
