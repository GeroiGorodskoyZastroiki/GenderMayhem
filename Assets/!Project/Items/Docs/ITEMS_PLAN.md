# 📋 План доработок системы предметов

Документ содержит задачи по развитию и доводке системы предметов.
Архитектура описана в [ITEMS.md](./ITEMS.md).

## 🔧 Ручная настройка в Unity Editor (блокирующее)

Преобразование префабов оружия под компонентную архитектуру. На каждом префабе сейчас один компонент-наследник `Weapon` (который был `Item` одновременно) — нужно разнести на несколько независимых компонентов.

### Универсальные шаги для каждого префаба оружия

1. Открыть префаб
2. Убедиться, что есть компонент `Item` (если был только компонент-наследник — заменить его на `Item`)
3. Добавить отдельный компонент `Gun` (для огнестрельного) или `Melee` (для холодного)
4. Перенести значения полей из старого компонента в новые (`AttackDistance`, `AttackSound`, и т.д.)
5. Заполнить поле `Id` (соответствующий `WeaponId`)
6. Для Guns: добавить компонент-паттерн и привязать его в поле `Gun._firingPatternMB`
7. Настроить `EventsGroup` (связи `ItemAction.Use` / `WeaponAction.Reload` с методами)
8. Проверить ссылки в сценах (если префаб использовался напрямую)

### Огнестрельное оружие (Guns)

Для каждого префаба: `Item` + `Gun` + паттерн.

| Префаб | `Gun.Id` | Паттерн | Примечание |
|--------|----------|---------|------------|
| `Guns/Pistol/Pistol.prefab` | `Pistol` | `SingleShotPattern` | базовый, дублировать с `Guns/!Common/Gun.prefab` |
| `Guns/Rifle/Rifle.prefab` | `Rifle` | `AutomaticFirePattern` | авто-стрельба |
| `Guns/Shotgun/Shotgun.prefab` | `Shotgun` | `ShotgunSpreadPattern` | `ShotCount` (по умолчанию 10) |

### Холодное оружие (Melee)

Для каждого префаба: `Item` + `Melee`.

| Префаб | `Melee.Id` | `IsLethal` | Примечание |
|--------|-----------|------------|------------|
| `Melee/Fists/Fists.prefab` | `Fists` | `false` | стартовое оружие |
| `Melee/Knife/Knife.prefab` | `Knife` | `true` | |
| `Melee/Bat/Bat.prefab` | `Bat` | `false` | |
| `Melee/Katana/Katana.prefab` | `Katana` | `true` | |

### Проверка ссылок в сценах и префабах персонажей

- [ ] `CharacterItemManager._fists` (теперь тип `Item`) — ссылка на префаб кулаков
- [ ] `CharacterItemManager._starterItem` — ссылка на стартовый предмет
- [ ] Все прочие ссылки на префабы оружия в проекте

## 🚧 Доработки кода

### Вынести настройки в ScriptableObject

Сейчас настройки (`MaxAmmo`, `CycleTime`, `ReloadTime`, `Spread`, звуки и т.д.) хранятся как поля на префабах. По архитектурному правилу проекта (Data + SO) их нужно перенести в `ScriptableObject`, чтобы один пресет можно было переиспользовать и редактировать централизованно.

- [ ] `WeaponDataSO` — общие настройки оружия (`AttackDistance`, `AttackSound`)
- [ ] `GunDataSO` — настройки огнестрельного (`ShotSound`, `ReloadSound`, `ShotSoundEmitData`, `MaxAmmo`, `CycleTime`, `ReloadTime`, `Spread`, `GunUtilities`)
- [ ] `MeleeDataSO` — настройки холодного (`HitSound`, `HitSoundEmitData`, `IsLethal`, `CooldownTime`)
- [ ] Создать ассеты `*DataSO` для каждого вида оружия (Pistol, Rifle, Shotgun, Fists, Knife, Bat, Katana)
- [ ] Привязать `*DataSO` в компонентах `Gun`/`Melee` на префабах

### Паттерны холодного оружия (опционально)

`Melee` сейчас не использует паттерны (поведение простое). Если потребуется специфика (разные типы ударов, комбо, добивание):

- [ ] Создать `IMeleeAttackPattern` по аналогии с `IFiringPattern` в `Weapons/Melee/!Common/AttackPatterns/`
- [ ] Реализовать конкретные паттерны (например, `SimpleAttackPattern`, `ComboAttackPattern`)
- [ ] Добавить поле `_attackPattern` в `Melee`
- [ ] Делегировать `Attack()` паттерну

### Прочее

- [ ] Удалить `Assets/!Project/Items/Weapons/!Common/Weapon.prefab` если он не используется как базовый (или обновить под новую архитектуру)
- [ ] Проверить, что `Guns/!Common/FiringModes/IAutomaticMode.cs` (legacy) не используется — удалить, если так
- [ ] Рассмотреть вынос runtime-состояния (`Ammo`, `IsCycling`, `IsReloading`) в отдельный Data-класс для сохранений/сети

## ✅ Приёмка

После выполнения задач:

- [ ] Проект компилируется без ошибок и предупреждений
- [ ] Все префабы оружия открываются в Unity без сообщений «Missing Script»
- [ ] Игрок может подобрать и использовать каждый вид оружия
- [ ] ИИ корректно подбирает оружие и атакует ( Gun → стреляет, Melee → бьёт )
- [ ] `WeaponId` корректно определяется для каждого оружия
- [ ] Кулаки (`Fists`) работают как стартовое оружие
