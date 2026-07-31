using System.Linq;
using System;
using UnityEngine;

/// <summary>
/// Атрибут для проверки наличия компонентов у дочерних объектов (вниз по иерархии).
/// Только проверяет и выводит ошибки, не создаёт компоненты.
/// Использование:
/// <code>
/// [RequireComponentsInChildren(typeof(Weapon))]
/// public class Character : MonoBehaviour { }
/// 
/// // Требуется хотя бы 1 ребёнок с компонентом (по умолчанию)
/// [RequireComponentsInChildren(requireAll: false, typeof(Weapon))]
/// 
/// // Требуются все дети с компонентом
/// [RequireComponentsInChildren(requireAll: true, typeof(Weapon))]
/// </code>
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class RequireComponentsInChildrenAttribute : Attribute
{
	/// <summary>
	/// Типы компонентов, которые должны быть у дочерних объектов.
	/// </summary>
	public readonly Type[] RequiredTypes;

	/// <summary>
	/// Если true, все дети должны иметь компонент.
	/// Если false, достаточно хотя бы 1 ребёнка с компонентом.
	/// </summary>
	public readonly bool RequireAll;

	/// <summary>
	/// Создаёт атрибут с указанием обязательных компонентов у детей (старый синтаксис для обратной совместимости).
	/// По умолчанию требует хотя бы 1 ребёнка с компонентом.
	/// </summary>
	/// <param name="requiredTypes">Типы компонентов (минимум 1)</param>
	public RequireComponentsInChildrenAttribute(params Type[] requiredTypes)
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
	/// Создаёт атрибут с указанием обязательных компонентов у детей.
	/// </summary>
	/// <param name="requireAll">Все дети должны иметь компонент или хотя бы 1</param>
	/// <param name="requiredTypes">Типы компонентов (минимум 1)</param>
	public RequireComponentsInChildrenAttribute(bool requireAll = false, params Type[] requiredTypes)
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
				Debug.LogError($"[RequireComponentsInChildren] Тип '{type.FullName}' не является Component!");
	}
}