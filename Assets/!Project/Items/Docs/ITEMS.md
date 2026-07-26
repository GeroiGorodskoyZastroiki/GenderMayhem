# 🎒 Система предметов

Документ описывает архитектуру системы предметов и оружия.

## 🎯 Принципы проектирования

### Компонентная архитектура

Предметы строятся на **независимых компонентах**, размещаемых на одном GameObject. Промежуточного базового класса для оружия нет — общий контракт задаёт интерфейс `IWeapon`.

```
Item (компонент) + Gun  (компонент) + IFiringPattern (компонент)  → огнестрельное оружие
                 + Melee (компонент)                                → холодное оружие
```

Конкретные виды оружия (пистолет, винтовка, дробовик, кулаки, бита, катана, нож) **не являются классами** — это префабы с настроенными компонентами и данными. Различия в поведении стрельбы задаются **компонентом-паттерном** (композиция).

### EventsGroup — связь ввода с действиями

`EventsGroup` (`Assets/!Project/!Common/Utils/EventsGroup/`) связывает ввод игрока с методами предмета. Геймдизайнер настраивает связи (тип ввода → методы) в инспекторе.

```
Игрок нажимает ЛКМ
  → PlayerInputManager определяет операцию (ItemAction.Use)
  → находит соответствующий SpecificEvent в EventsGroup предмета
  → вызывает связанный метод (например, Gun.Attack)
```

`EventsGroup` — сериализуемый класс (не MonoBehaviour), хранит `List<SpecificEvent<Enum>> Events`.

## 🏗️ Компоненты

### Item — `!Common/Item.cs`

```csharp
public abstract class Item : MonoBehaviour
```

Базовый компонент **любого** предмета (оружие, расходник и т.д.).

| Категория | Члены |
|-----------|-------|
| **Ссылки** (кэшируются в `Start`) | `Rigidbody`, `Collider` (`PolygonCollider2D`), `AudioSource`, `AudioSourceEmitter`, `SpriteRenderer`, `EventsGroup` |
| **Звуки** | `PickUpSound`, `ThrowSound` |
| **Физика** | управление слоем коллизий (`Ignore Collisions` / `Items`) и сном rigidbody при малой скорости (`_sleepVelocity`, `_ignoreVelocity`) |
| **Урон при падении** | наносит `FallUnconscious` персонажу при ударе с большой скоростью (`mass * velocity > KnockdownForce`) |
| **Методы** | `Start()`, `Update()`, `OnCollisionStay2D()`, `OnPickUp()`, `OnThrow()` |

### IWeapon — `Weapons/!Common/IWeapon.cs`

```csharp
public interface IWeapon
{
    WeaponId Id { get; }              // идентификатор типа оружия
    float AttackDistance { get; }     // расстояние атаки
    Item Item { get; }                // базовый компонент предмета
}
```

Маркерный интерфейс для оружия (`Gun`, `Melee`). Используется для проверки «является ли предмет оружием» без привязки к конкретным классам.

```csharp
// проверка "это оружие?"
if (item.GetComponent<IWeapon>() != null) { ... }

// получить AttackDistance любого оружия
if (item.GetComponent<IWeapon>() is { } weapon)
    distance = weapon.AttackDistance;
```

### Gun — `Weapons/Guns/!Common/Gun.cs`

```csharp
[RequireComponent(typeof(Item))]
public class Gun : MonoBehaviour, IWeapon
```

Компонент огнестрельного оружия. Доступ к `Item` — через свойство `Item` (`GetComponent<Item>()` в `Awake`).

| Категория | Члены |
|-----------|-------|
| **IWeapon** | `Id`, `AttackDistance`, `Item` |
| **Общие поля оружия** | `AttackSound`, `Attacked` (`UnityEvent`) |
| **Звуки стрельбы** | `ShotSound`, `ReloadSound`, `_shotSoundEmitData` |
| **Боезапас** | `MaxAmmo`, `Ammo` (`SerializableReactiveProperty<int>`), `AmmoIsOut` (`Action`, вызывается при `Ammo < 1`) |
| **Темп** | `_cycleTime` (кулдаун между выстрелами), `IsCycling`, `_muzzleFlashTime` |
| **Перезарядка** | `ReloadTime`, `IsReloading` |
| **Разброс** | `Spread` (градусы) |
| **Утилиты** | `GunUtilities` (префабы Bullet/Shell/Magazine + точки спавна) |
| **Паттерн** | `_firingPatternMB` (`MonoBehaviour`), `_firingPattern` (`IFiringPattern`) |

**Методы:**

| Метод | Описание |
|-------|----------|
| `Attack()` | точка входа для `ItemAction.Use` → `Shoot()` → при успехе `OnAttacked()` |
| `Shoot()` | проверка `Ammo > 0 && !IsCycling`, расход патрона, `Fire()`, muzzle flash, звук, `Cycle()` |
| `Fire()` | делегирует паттерну: `_firingPattern?.Fire(this)` |
| `AltAttack()` | `_firingPattern?.AltFire(this)` + звук `AttackSound` |
| `StopAttack()` | `_firingPattern?.StopFire(this)` (для авто-стрельбы при отпускании кнопки) |
| `Reload()` | корутина: задержка → `IsReloading=true` → звук → ожидание → `IsReloading=false` → `SpawnMagazine()` → `Ammo = MaxAmmo` |
| `SpawnBullet()` / `SpawnShell()` / `SpawnMagazine()` | инстанцирование объектов (вызываются паттернами и `Reload`) |

### Melee — `Weapons/Melee/!Common/Melee.cs`

```csharp
[RequireComponent(typeof(Item))]
public class Melee : MonoBehaviour, IWeapon
```

Компонент холодного оружия. `Fists` (кулаки) — это `Melee` с `Id == WeaponId.Fists`.

| Категория | Члены |
|-----------|-------|
| **IWeapon** | `Id`, `AttackDistance`, `Item` |
| **Общие поля оружия** | `AttackSound`, `Attacked` (`UnityEvent`) |
| **Melee-поля** | `HitSound`, `_hitSoundEmitData`, `IsLethal`, `CooldownTime` |

**Методы:**

| Метод | Описание |
|-------|----------|
| `Attack()` | проигрывает `AttackSound` + тряска камеры игрока (`CameraShakeSource`) + `Attacked.Invoke()` |

## 🔫 Паттерны стрельбы — `Weapons/Guns/!Common/FiringModes/`

Паттерны относятся **только к Guns** и задают специфику стрельбы (композиция).

```csharp
public interface IFiringPattern
{
    void Fire(Gun gun);       // основная стрельба (спавн снарядов)
    void AltFire(Gun gun);    // альтернативная атака
    void StopFire(Gun gun);   // остановка (отпускание кнопки)
}
```

Паттерн — `MonoBehaviour`, добавляется на тот же GameObject, что и `Gun`, привязывается к полю `Gun._firingPatternMB` в инспекторе (или автоматически через `GetComponent`).

| Паттерн | Тип оружия | Поведение `Fire()` | `AltFire()` / `StopFire()` |
|---------|------------|--------------------|-----------------------------|
| `SingleShotPattern` | Пистолет | 1 пуля + 1 гильза | — |
| `AutomaticFirePattern` | Винтовка | 1 пуля + 1 гильза | `AltFire` запускает авто-стрельбу корутиной, `StopFire` останавливает |
| `ShotgunSpreadPattern` | Дробовик | `ShotCount` пуль за выстрел (по умолчанию 10) | — |

Новый тип оружия (гранатомёт, лазер) = новый `IFiringPattern`, без изменения `Gun`.

## 📊 Enums

- **`ItemAction`** (`!Common/ItemAction.cs`) — `Use`, `UseCanceled`, `AltUse`
- **`WeaponAction`** (`Weapons/!Common/WeaponAction.cs`) — `Reload`
- **`WeaponId`** (`Weapons/!Common/WeaponId.cs`) — `Fists=0`, `Knife=1`, `Bat=2`, `Katana=3`, `Pistol=4`, `Shotgun=5`, `Rifle=6`

## 📁 Структура проекта

```
Assets/!Project/Items/
├── Docs/
│   ├── ITEMS.md                                # этот документ (архитектура)
│   └── ITEMS_PLAN.md                           # план доработок
├── !Common/
│   ├── Item.cs                                 # базовый предмет (abstract)
│   └── ItemAction.cs                           # enum ItemAction {Use, UseCanceled, AltUse}
└── Weapons/
    ├── !Common/                                # общее для ВСЕГО оружия
    │   ├── IWeapon.cs                          # интерфейс-маркер оружия
    │   ├── WeaponId.cs                         # enum WeaponId
    │   ├── WeaponAction.cs                     # enum WeaponAction {Reload}
    │   ├── Weapon.prefab                       # базовый префаб оружия
    │   └── PickUp.mp3, Whoosh.wav
    ├── Guns/
    │   ├── !Common/
    │   │   ├── Gun.cs                          # компонент Gun : MonoBehaviour, IWeapon
    │   │   ├── Gun.prefab                      # базовый префаб пистолета
    │   │   ├── GunUtilities.cs                 # префабы + точки спавна (Bullet/Shell/Magazine)
    │   │   ├── FiringModes/                    # паттерны стрельбы (только для Guns)
    │   │   │   ├── IFiringPattern.cs
    │   │   │   ├── SingleShotPattern.cs        # пистолет
    │   │   │   ├── AutomaticFirePattern.cs     # винтовка
    │   │   │   └── ShotgunSpreadPattern.cs     # дробовик
    │   │   └── Shot/                           # Bullet, Shell, MuzzleFlash, Magazine
    │   ├── Pistol/                             # префаб + ассеты пистолета
    │   ├── Rifle/                              # префаб + ассеты винтовки
    │   └── Shotgun/                            # префаб + ассеты дробовика
    └── Melee/
        ├── !Common/
        │   ├── Melee.cs                        # компонент Melee : MonoBehaviour, IWeapon
        │   ├── Melee.prefab                    # базовый префаб оружия ближнего боя
        │   └── Sounds/
        ├── Bat/                                # префаб + ассеты биты
        ├── Fists/                              # префаб + ассеты кулаков
        ├── Katana/                             # префаб + ассеты катаны
        └── Knife/                              # префаб + ассеты ножа
```

Конкретные виды оружия (Pistol, Rifle, Shotgun, Bat, Fists, Katana, Knife) существуют **только как префабы** — отдельные классы для них не создаются.

## 🔧 Настройка оружия в префабе

### Огнестрельное (например, новый пистолет)

На одном GameObject **3 компонента**:
1. `Item` — физика, общие ссылки
2. `Gun` — стрельба, боезапас
3. `IFiringPattern` (например, `SingleShotPattern`) — специфика стрельбы

**Шаги:**
1. Дублировать `Guns/!Common/Gun.prefab`
2. В компоненте `Gun`:
   - `Id` = `Pistol` (WeaponId)
   - `MaxAmmo`, `_cycleTime`, `ReloadTime`, `Spread`
   - `ShotSound`, `ReloadSound`, `AttackSound`, `_shotSoundEmitData`
   - `AttackDistance`
   - `GunUtilities` (префабы Bullet/Shell/Magazine)
   - `_firingPatternMB` → перетащить компонент-паттерн
3. Настроить `EventsGroup` (связь `ItemAction.Use` → `Gun.Attack`, `WeaponAction.Reload` → корутину и т.д.)

### Холодное (например, новый нож)

На одном GameObject **2 компонента**:
1. `Item`
2. `Melee`

**Шаги:**
1. Дублировать `Melee/!Common/Melee.prefab`
2. В компоненте `Melee`:
   - `Id` = `Knife` (WeaponId)
   - `HitSound`, `_hitSoundEmitData`, `IsLethal`, `CooldownTime`
   - `AttackSound`, `AttackDistance`
3. Настроить `EventsGroup`

### Кулаки (Fists)

Тот же `Melee`, но `Id = Fists`. Проверка в коде:

```csharp
if (item.GetComponent<Melee>() is { Id: WeaponId.Fists }) { ... }
```

## 🧩 Работа с предметами во внешнем коде

Поскольку `Gun`/`Melee` — отдельные компоненты (не наследники `Item`), доступ к ним через `GetComponent`:

```csharp
Item item = Character.ItemManager.Item;

// получить Gun (если это огнестрел)
if (item.GetComponent<Gun>() is { } gun) { ... }

// получить Melee (если это холодное)
if (item.GetComponent<Melee>() is { } melee) { ... }

// проверить, что предмет — оружие (любое)
if (item.GetComponent<IWeapon>() != null) { ... }

// получить общие данные оружия
if (item.GetComponent<IWeapon>() is { } weapon)
    distance = weapon.AttackDistance;
```

## 🔗 Сильные стороны

- **Нет наследования** — `Gun`/`Melee` независимые компоненты, можно комбинировать
- **Минимум связей** — `Item` не знает про `Gun`/`Melee`, доступ через `GetComponent`
- **Расширяемость** — новый тип оружия = новый паттерн, ядро не меняется
- **Явный контракт** — `IWeapon` описывает что есть у любого оружия
- **Геймдизайнер-friendly** — тип оружия настраивается в инспекторе (поля + компонент-паттерн)

## ⚠️ Замечания

- Все скрипты без namespace (глобальный namespace)
- `IFiringPattern` реализуется через `MonoBehaviour` (нельзя сериализовать интерфейс напрямую), ссылка хранится как `MonoBehaviour` и приводится к интерфейсу в `Start()`
- Runtime-данные (`Ammo`, `IsCycling`, `IsReloading`) хранятся в самих компонентах; настройки — поля инспектора
