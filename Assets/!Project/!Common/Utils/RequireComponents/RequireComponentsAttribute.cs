using System.Linq;
using System;
using UnityEngine;

/// <summary>
/// Атрибут для автоматического добавления нескольких компонентов к GameObject.
/// Работает аналогично RequireComponent, но поддерживает неограниченное количество типов.
/// Использование:
/// <code>
/// [RequireComponents(typeof(Rigidbody2D), typeof(Collider2D), typeof(Health), typeof(AudioSource))]
/// public class Player : MonoBehaviour { }
/// 
/// // Без автоматического добавления, только проверки:
/// [RequireComponents(false, typeof(Rigidbody2D))]
/// public class Enemy : MonoBehaviour { }
/// </code>
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class RequireComponentsAttribute : Attribute
{
	/// <summary>
	/// Типы компонентов, которые должны быть автоматически добавлены.
	/// </summary>
	public readonly Type[] RequiredTypes;

	/// <summary>
	/// Если true, компоненты будут автоматически добавлены.
	/// Если false, будет выводиться ошибка при отсутствии компонента.
	/// </summary>
	public readonly bool AutoAdd;

	/// <summary>
	/// Создаёт атрибут с указанием обязательных компонентов.
	/// </summary>
	/// <param name="requiredTypes">Типы компонентов (минимум 1)</param>
	/// <param name="autoAdd">Добавлять компоненты автоматически или только проверять</param>
	public RequireComponentsAttribute(params Type[] requiredTypes) => AutoAdd = true;

	/// <summary>
	/// Создаёт атрибут с указанием обязательных компонентов и явным указанием autoAdd.
	/// Используйте с именованными параметрами: [RequireComponents(requiredTypes: new[] { typeof(A) }, autoAdd: false)]
	/// </summary>
	/// <param name="autoAdd">Добавлять компоненты автоматически или только проверять</param>
	/// <param name="requiredTypes">Типы компонентов (минимум 1)</param>
	public RequireComponentsAttribute(bool autoAdd = true, Type[] requiredTypes = null)
	{
		AutoAdd = autoAdd;

		if (requiredTypes == null || requiredTypes.Length == 0)
		{
			RequiredTypes = Array.Empty<Type>();
			return;
		}

		// Фильтруем валидные типы компонентов
		RequiredTypes = requiredTypes
			.Where(type => type != null && typeof(Component).IsAssignableFrom(type))
			.ToArray();

		// Логируем невалидные типы
		if (RequiredTypes.Length != requiredTypes.Length)
			foreach (var type in requiredTypes.Where(t => t != null && !typeof(Component).IsAssignableFrom(t)))
				Debug.LogError($"[RequireComponents] Тип '{type.FullName}' не является Component!");
	}

	/// <summary>
	/// Проверяет, имеет ли компонент все обязательные компоненты.
	/// </summary>
	public bool IsComplete(Component component) =>
		component == null || RequiredTypes.Length == 0 || RequiredTypes.All(type => component.gameObject.GetComponent(type) != null);
}