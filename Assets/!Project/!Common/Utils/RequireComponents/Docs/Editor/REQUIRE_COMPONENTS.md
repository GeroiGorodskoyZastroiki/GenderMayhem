# REQUIRE COMPONENTS

Система RequireComponents предоставляет набор атрибутов для автоматической проверки и добавления обязательных компонентов к GameObject в Unity. Атрибуты поддерживают неограниченное количество типов, в отличие от стандартного Unity RequireComponent.

## 🎯 Назначение

Автоматизирует проверку наличия требуемых компонентов на GameObject и их иерархии, помогает избегать ошибок в рантайме из-за отсутствующих зависимостей.

## 📦 Состав системы

### RequireComponentsAttribute

Основной атрибут для проверки и автоматического добавления компонентов на GameObject. Работает аналогично стандартному RequireComponent, но поддерживает неограниченное количество типов.

**Конструкторы:**
```csharp
public RequireComponentsAttribute(params Type[] requiredTypes)
public RequireComponentsAttribute(bool autoAdd = true, Type[] requiredTypes = null)
```

**Параметры:**
- `requiredTypes` — массив типов компонентов, которые должны быть на GameObject
- `autoAdd` — если true, компоненты добавляются автоматически; если false — выводится только ошибка

**Особенности:**
- Работает с наследованием — атрибуты из родительских классов проверяются автоматически
- Автоматическое добавление компонентов при выделении GameObject в иерархии
- Поддержка проверки только без создания через параметр `autoAdd = false`

### RequireComponentsInHierarchyAttribute

Проверяет наличие компонентов во всей иерархии GameObject: всех родителей вверх и всех детей и внуков вниз по иерархии.

**Конструктор:**
```csharp
public RequireComponentsInHierarchyAttribute(bool requireAll = false, params Type[] requiredTypes)
```

**Параметры:**
- `requiredTypes` — массив типов компонентов, которые должны быть в иерархии
- `requireAll` — если true, все родители и дети должны иметь компонент; если false, достаточно хотя бы 1 родителя или ребёнка с компонентом (по умолчанию)

**Особенности:**
- Не создаёт компоненты — только проверяет и выводит ошибки
- Проверяет родителей вверх по иерархии
- Проверяет детей и внуков вниз по иерархии
- Выводит ошибку, если у GameObject нет родителей и/или детей (в зависимости от RequireAll)
- Не проверяет сам GameObject (это делает RequireComponents)

### RequireComponentsInChildrenAttribute

Проверяет наличие компонентов у дочерних объектов вниз по иерархии (все дети и внуки).

**Конструктор:**
```csharp
public RequireComponentsInChildrenAttribute(bool requireAll = false, params Type[] requiredTypes)
```

**Параметры:**
- `requiredTypes` — массив типов компонентов, которые должны быть у дочерних объектов
- `requireAll` — если true, все дети должны иметь компонент; если false, достаточно хотя бы 1 ребёнка с компонентом (по умолчанию)

**Особенности:**
- Не создаёт компоненты — только проверяет и выводит ошибки
- Проверяет всех детей и внуков вниз по иерархии
- Выводит ошибку, если у GameObject нет дочерних объектов
- Не проверяет родителей

### RequireComponentsInParentAttribute

Проверяет наличие компонентов у родительских объектов вверх по иерархии.

**Конструктор:**
```csharp
public RequireComponentsInParentAttribute(bool requireAll = false, params Type[] requiredTypes)
```

**Параметры:**
- `requiredTypes` — массив типов компонентов, которые должны быть у родительских объектов
- `requireAll` — если true, все родители должны иметь компонент; если false, достаточно хотя бы 1 родителя с компонентом (по умолчанию)

**Особенности:**
- Не создаёт компоненты — только проверяет и выводит ошибки
- Проверяет всех родителей вверх по иерархии
- Выводит ошибку, если у GameObject нет родительских объектов

## 📊 Сравнительная таблица атрибутов

| Атрибут | Что проверяет | Автосоздание | Параметр RequireAll |
|---------|---------------|--------------|---------------------|
| **RequireComponents** | Сам GameObject | Да (если autoAdd = true) или Нет (если autoAdd = false) | Нет |
| **RequireComponentsInHierarchy** | Всех родителей вверх + всех детей вниз | Нет (только проверка) | Да |
| **RequireComponentsInChildren** | Всех детей вниз по иерархии | Нет (только проверка) | Да |
| **RequireComponentsInParent** | Всех родителей вверх по иерархии | Нет (только проверка) | Да |

## 🔧 Дополнительные параметры

### RequireAll

Параметр `RequireAll` доступен для всех иерархических атрибутов (InHierarchy, InChildren, InParent) и регулирует строгость проверки:

- **`RequireAll = false` (по умолчанию):** достаточно, чтобы **хотя бы 1** родитель/ребёнок имел компонент
- **`RequireAll = true`:** требуются **ВСЕ** родители/дети с компонентом

**Примеры:**
```csharp
// Хотя бы 1 родитель имеет LevelManager
[RequireComponentsInParent(typeof(LevelManager))]

// Хотя бы 1 ребёнок имеет Weapon
[RequireComponentsInChildren(typeof(Weapon))]

// ВСЕ дети должны иметь Shield
[RequireComponentsInChildren(requireAll: true, typeof(Shield))]
```

## 💻 Примеры использования

### RequireComponents

Автоматическое добавление компонентов на сам объект:
```csharp
[RequireComponents(typeof(Rigidbody2D), typeof(Collider2D))]
public class Player : MonoBehaviour
{
}
```

Только проверка без добавления:
```csharp
[RequireComponents(autoAdd: false, requiredTypes: new[] { typeof(GameManager) })]
public class Enemy : MonoBehaviour
{
}
```

### RequireComponentsInHierarchy

Проверка всей иерархии (родители вверх + дети вниз), достаточно хотя бы 1:
```csharp
[RequireComponentsInHierarchy(typeof(Shield))]
public class Character : MonoBehaviour
{
}
```

Проверка всей иерархии, требуются ВСЕ родители и дети:
```csharp
[RequireComponentsInHierarchy(requireAll: true, typeof(Shield))]
public class Character : MonoBehaviour
{
}
```

Проверка всей иерархии с несколькими типами компонентов:
```csharp
[RequireComponentsInHierarchy(typeof(Shield), typeof(Health))]
public class Character : MonoBehaviour
{
}
```

### RequireComponentsInChildren

Проверка только дочерних компонентов, достаточно хотя бы 1:
```csharp
[RequireComponentsInChildren(typeof(Weapon))]
public class Character : MonoBehaviour
{
}
```

Проверка только дочерних компонентов, требуются ВСЕ дети:
```csharp
[RequireComponentsInChildren(requireAll: true, typeof(Weapon))]
public class Character : MonoBehaviour
{
}
```

Проверка дочерних компонентов с несколькими типами:
```csharp
[RequireComponentsInChildren(typeof(Weapon), typeof(Shield))]
public class Character : MonoBehaviour
{
}
```

### RequireComponentsInParent

Проверка только родительских компонентов, достаточно хотя бы 1:
```csharp
[RequireComponentsInParent(typeof(LevelManager))]
public class Player : MonoBehaviour
{
}
```

Проверка только родительских компонентов, требуются ВСЕ родители:
```csharp
[RequireComponentsInParent(requireAll: true, typeof(LevelManager))]
public class Player : MonoBehaviour
{
}
```

Проверка родительских компонентов с несколькими типами:
```csharp
[RequireComponentsInParent(typeof(LevelManager), typeof(GameState))]
public class Player : MonoBehaviour
{
}
```

### Комбинирование атрибутов

Можно использовать несколько атрибутов одновременно:
```csharp
[RequireComponents(typeof(Rigidbody2D), typeof(Collider2D))]
[RequireComponentsInHierarchy(typeof(Health))]
[RequireComponentsInChildren(typeof(Weapon))]
public class Character : MonoBehaviour
{
}
```

### Реалистичный пример из проекта

```csharp
using UnityEngine;
using VContainer;
using VContainer.Unity;

// Требуемые компоненты на самом GameObject (с автодобавлением)
[RequireComponents(
    typeof(CharacterItemManager),
    typeof(CharacterHealth),
    typeof(Rigidbody2D),
    typeof(Animator),
    typeof(AudioSource),
    typeof(CharacterStateController),
    typeof(CharacterCombat),
    typeof(CharacterBody),
    typeof(CharacterAnimatorController)
)]
// Требуемые компоненты у детей (достаточно хотя бы 1 ребёнка с каждым компонентом)
[RequireComponentsInChildren(
    typeof(CharacterMeleeAttack),
    typeof(ColliderTriggerTagFilter)
)]
public abstract class CharacterLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        var itemManager = GetComponent<CharacterItemManager>();
        var health = GetComponent<CharacterHealth>();
        
        // Регистрация зависимостей
        builder.RegisterInstance(itemManager.DataSO.Data).AsSelf().AsImplementedInterfaces();
        builder.RegisterInstance(health.DataSO.Data).AsSelf().AsImplementedInterfaces();
    }
}
```

### Наследование атрибутов

Атрибуты работают с наследованием. Если дочерний класс имеет свой RequireComponents, то вместе с ним проверяются атрибуты родительских классов:

```csharp
[RequireComponents(typeof(CharacterHealth), typeof(CharacterCombat))]
public class CharacterLifetimeScope : LifetimeScope
{
}

[RequireComponents(typeof(PlayerMovement))]
public class PlayerLifetimeScope : CharacterLifetimeScope
{
    // GameObject получит все компоненты:
    // - CharacterHealth (из CharacterLifetimeScope)
    // - CharacterCombat (из CharacterLifetimeScope)
    // - PlayerMovement (из PlayerLifetimeScope)
}
```

## ⚙️ Работа системы

### RequireComponentsHandler

Редакторский скрипт, который обрабатывает все RequireComponents атрибуты:

- Подписывается на изменения иерархии Unity
- При изменении иерархии проверяет все GameObject в сцене
- Автоматически добавляет недостающие компоненты (если autoAdd = true)
- Выводит ошибки при отсутствии обязательных компонентов (если autoAdd = false или для атрибутов только проверки)

**Обработка происходит:**
- При выделении GameObject в иерархии
- При изменении иерархии сцены
- Не происходит во время игры или компиляции

## 📝 Логирование

Система выводит сообщения в консоль Unity с префиксами:
- `[RequireComponents]` — для RequireComponentsAttribute
- `[RequireComponentsInHierarchy]` — для RequireComponentsInHierarchyAttribute
- `[RequireComponentsInChildren]` — для RequireComponentsInChildrenAttribute
- `[RequireComponentsInParent]` — для RequireComponentsInParentAttribute

**Форматы сообщений об ошибках:**

**Отсутствие компонента:**
```
[AttributePrefix] GameObjectName не имеет компонента ComponentName (требуется для ComponentTypeName)
```

**Отсутствие родительских/дочерних объектов:**
```
[RequireComponentsInChildren] GameObjectName не имеет дочерних объектов (требуется для ComponentTypeName)
[RequireComponentsInParent] GameObjectName не имеет родительских объектов (требуется для ComponentTypeName)
[RequireComponentsInHierarchy] GameObjectName не имеет родительских и/или дочерних объектов (требуется для ComponentTypeName)
```

**Отсутствие компонента при RequireAll = true:**
```
[RequireComponentsInChildren] ChildName (родитель: GameObjectName) не имеет компонента ComponentName (требуются ВСЕ для ComponentTypeName)
```

**Отсутствие компонента при RequireAll = false:**
```
[RequireComponentsInChildren] Ни один дочерний объект GameObjectName не имеет компонента ComponentName (требуется хотя бы 1 для ComponentTypeName)
[RequireComponentsInParent] Ни один родительский объект GameObjectName не имеет компонента ComponentName (требуется хотя бы 1 для ComponentTypeName)
```

