using System.Linq;
using System;
using UnityEngine;

/// <summary>
/// Атрибут для проверки наличия компонентов у родительских объектов.
/// Только проверяет и выводит ошибки, не создаёт компоненты.
/// Использование:
/// <code>
/// [RequireComponentsInParent(typeof(GameManager))]
/// public class Player : MonoBehaviour { }
/// 
/// // Требуется хотя бы 1 родитель с компонентом (по умолчанию)
/// [RequireComponentsInParent(requireAll: false, typeof(GameManager))]
/// 
/// // Требуются все родители с компонентом
/// [RequireComponentsInParent(requireAll: true, typeof(GameManager))]
/// </code>
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class RequireComponentsInParentAttribute : Attribute
{
	/// <summary>
	/// Типы компонентов, которые должны быть у родительских объектов.
	/// </summary>
	public readonly Type[] RequiredTypes;

	/// <summary>
	/// Если true, все родители должны иметь компонент.
	/// Если false, достаточно хотя бы 1 родителя с компонентом.
	/// </summary>
	public readonly bool RequireAll;

	/// <summary>
	/// Создаёт атрибут с указанием обязательных компонентов у родителя (старый синтаксис для обратной совместимости).
	/// По умолчанию требует хотя бы 1 родителя с компонентом.
	/// </summary>
	/// <param name="requiredTypes">Типы компонентов (минимум 1)</param>
	public RequireComponentsInParentAttribute(params Type[] requiredTypes)
	{
		RequireAll = false;

		if (requiredTypes == null || requiredTypes.Length == 0)
		{
			RequiredTypes = Array.Empty<Type>();
			return;
		}

		// Фильтруем валидные типы компонентов
		RequiredTypes = requiredTypes
			.Where(t => t != null && typeof(Component).IsAssignableFrom(t))
			.ToArray();
	}

	/// <summary>
	/// Создаёт атрибут с указанием обязательных компонентов у родителя.
	/// </summary>
	/// <param name="requireAll">Все родители должны иметь компонент или хотя бы 1</param>
	/// <param name="requiredTypes">Типы компонентов (минимум 1)</param>
	public RequireComponentsInParentAttribute(bool requireAll = false, params Type[] requiredTypes)
	{
		RequireAll = requireAll;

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
				Debug.LogError($"[RequireComponentsInParent] Тип '{type.FullName}' не является Component!");
	}
}