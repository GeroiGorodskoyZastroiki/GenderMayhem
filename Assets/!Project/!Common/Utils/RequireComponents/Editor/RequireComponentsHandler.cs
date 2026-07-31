using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public class RequireComponentsHandler
{
	static RequireComponentsHandler() =>
		EditorApplication.hierarchyChanged += OnHierarchyChanged;

	private static void OnHierarchyChanged()
	{
		if (EditorApplication.isPlaying || EditorApplication.isCompiling || BuildPipeline.isBuildingPlayer)
			return;

		foreach (var obj in Selection.gameObjects)
			ProcessGameObject(obj);

		for (int i = 0; i < EditorSceneManager.sceneCount; i++)
		{
			var scene = EditorSceneManager.GetSceneAt(i);
			foreach (var rootObj in scene.GetRootGameObjects())
				ProcessGameObjectRecursive(rootObj);
		}
	}

	private static void ProcessGameObjectRecursive(GameObject obj)
	{
		if (obj == null)
			return;

		ProcessGameObject(obj);

		foreach (Transform child in obj.transform)
			ProcessGameObjectRecursive(child.gameObject);
	}

	private static void ProcessGameObject(GameObject obj)
	{
		if (obj == null)
			return;

		try
		{
			var components = obj.GetComponents<MonoBehaviour>();
			bool needsSave = false;

			foreach (var component in components)
			{
				if (component == null)
					continue;

				var componentType = component.GetType();
				if (componentType == null)
					continue;

				var allTypes = new System.Collections.Generic.List<System.Type>();

				// Собираем все типы в цепочке наследования
				for (var currentType = componentType; currentType != null; currentType = currentType.BaseType)
					allTypes.Add(currentType);

				// Ищем RequireComponents в каждом типе отдельно
				foreach (var type in allTypes)
				{
					if (type == null)
						continue;

					var requireAttribute = (RequireComponentsAttribute)Attribute.GetCustomAttribute(
						type, typeof(RequireComponentsAttribute), inherit: false);

					if (requireAttribute != null && requireAttribute.RequiredTypes != null && requireAttribute.RequiredTypes.Length > 0)
						foreach (var requiredType in requireAttribute.RequiredTypes)
							if (requiredType != null && obj.GetComponent(requiredType) == null)
							{
								if (requireAttribute.AutoAdd)
								{
									Undo.AddComponent(obj, requiredType);
									needsSave = true;
								}
								else
									Debug.LogError($"[RequireComponents] {obj.name} не имеет компонента {requiredType.Name} (требуется для {componentType.Name})");
							}

					// RequireComponentsInHierarchy - проверяем всех детей
					var hierarchyAttribute = (RequireComponentsInHierarchyAttribute)Attribute.GetCustomAttribute(
						type, typeof(RequireComponentsInHierarchyAttribute), inherit: false);

					if (hierarchyAttribute != null && hierarchyAttribute.RequiredTypes != null && hierarchyAttribute.RequiredTypes.Length > 0)
						ProcessHierarchyRequirements(obj, componentType, hierarchyAttribute.RequiredTypes, hierarchyAttribute.RequireAll);

					// RequireComponentsInChildren - проверяем только прямых детей
					var childrenAttribute = (RequireComponentsInChildrenAttribute)Attribute.GetCustomAttribute(
						type, typeof(RequireComponentsInChildrenAttribute), inherit: false);

					if (childrenAttribute != null && childrenAttribute.RequiredTypes != null && childrenAttribute.RequiredTypes.Length > 0)
						ProcessChildrenRequirements(obj, componentType, childrenAttribute.RequiredTypes, childrenAttribute.RequireAll);

					// RequireComponentsInParent - проверяем родительские объекты
					var parentAttribute = (RequireComponentsInParentAttribute)Attribute.GetCustomAttribute(
						type, typeof(RequireComponentsInParentAttribute), inherit: false);

					if (parentAttribute != null && parentAttribute.RequiredTypes != null && parentAttribute.RequiredTypes.Length > 0)
						ProcessParentRequirements(obj, componentType, parentAttribute.RequiredTypes, parentAttribute.RequireAll);
				}
			}

			if (needsSave)
				EditorUtility.SetDirty(obj);
		}
		catch (System.Exception ex)
		{
			Debug.LogError($"[RequireComponents] Ошибка при обработке GameObject '{obj?.name ?? "NULL"}': {ex.Message}\n{ex.StackTrace}");
		}
	}

	private static void ProcessHierarchyRequirements(GameObject obj, System.Type componentType, System.Type[] requiredTypes, bool requireAll)
	{
		if (obj == null || requiredTypes == null || requiredTypes.Length == 0)
			return;

		try
		{
			var children = obj.GetComponentsInChildren<Transform>(includeInactive: true);
			var parents = new System.Collections.Generic.List<Transform>();

			// Собираем всех родителей вверх по иерархии
			var current = obj.transform.parent;
			while (current != null)
			{
				parents.Add(current);
				current = current.parent;
			}

			// Проверяем отсутствие детей
			if (children == null || children.Length == 0)
				Debug.LogError($"[RequireComponentsInHierarchy] {obj.name} не имеет дочерних объектов (требуется для {componentType.Name})");
			else if (children.Length == 1) // только сам объект
				Debug.LogError($"[RequireComponentsInHierarchy] {obj.name} не имеет дочерних объектов (требуется для {componentType.Name})");

			// Проверяем отсутствие родителей
			if (parents.Count == 0)
				Debug.LogError($"[RequireComponentsInHierarchy] {obj.name} не имеет родительских объектов (требуется для {componentType.Name})");

			// Проверяем детей и внуков вниз по иерархии
			if (children != null && children.Length > 1)
			{
				foreach (Transform child in children)
				{
					if (child == null || child == obj.transform)
						continue;

					foreach (var requiredType in requiredTypes)
						if (requiredType != null)
						{
							var hasComponent = child.GetComponent(requiredType) != null;
							if (!hasComponent)
							{
								if (requireAll)
									Debug.LogError($"[RequireComponentsInHierarchy] {child.name} (родитель: {obj.name}) не имеет компонента {requiredType.Name} (требуется для {componentType.Name})");
							}
						}
				}

				// Если requireAll = false, проверяем, что хотя бы 1 ребёнок имеет компонент
				if (!requireAll)
				{
					foreach (var requiredType in requiredTypes)
						if (requiredType != null)
						{
							var found = false;
							foreach (Transform child in children)
							{
								if (child == null || child == obj.transform)
									continue;

								if (child.GetComponent(requiredType) != null)
								{
									found = true;
									break;
								}
							}

							if (!found)
								Debug.LogError($"[RequireComponentsInHierarchy] Ни один дочерний объект {obj.name} не имеет компонента {requiredType.Name} (требуется хотя бы 1 для {componentType.Name})");
						}
				}
			}

			// Проверяем родителей вверх по иерархии
			if (parents.Count > 0)
			{
				foreach (Transform parent in parents)
				{
					if (parent == null)
						continue;

					foreach (var requiredType in requiredTypes)
						if (requiredType != null)
						{
							var hasComponent = parent.GetComponent(requiredType) != null;
							if (!hasComponent)
							{
								if (requireAll)
									Debug.LogError($"[RequireComponentsInHierarchy] {parent.name} (ребёнок: {obj.name}) не имеет компонента {requiredType.Name} (требуется для {componentType.Name})");
							}
						}
				}

				// Если requireAll = false, проверяем, что хотя бы 1 родитель имеет компонент
				if (!requireAll)
				{
					foreach (var requiredType in requiredTypes)
						if (requiredType != null)
						{
							var found = false;
							foreach (Transform parent in parents)
							{
								if (parent == null)
									continue;

								if (parent.GetComponent(requiredType) != null)
								{
									found = true;
									break;
								}
							}

							if (!found)
								Debug.LogError($"[RequireComponentsInHierarchy] Ни один родительский объект {obj.name} не имеет компонента {requiredType.Name} (требуется хотя бы 1 для {componentType.Name})");
						}
				}
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError($"[RequireComponentsInHierarchy] Ошибка при обработке GameObject '{obj?.name ?? "NULL"}': {ex.Message}");
		}
	}

	private static void ProcessChildrenRequirements(GameObject obj, System.Type componentType, System.Type[] requiredTypes, bool requireAll)
	{
		if (obj == null || requiredTypes == null || requiredTypes.Length == 0)
			return;

		try
		{
			var children = obj.GetComponentsInChildren<Transform>(includeInactive: true);
			var actualChildren = new System.Collections.Generic.List<Transform>();

			// Фильтруем только настоящих детей (не сам объект)
			if (children != null)
			{
				foreach (Transform child in children)
					if (child != null && child != obj.transform)
						actualChildren.Add(child);
			}

			// Проверяем отсутствие детей
			if (actualChildren.Count == 0)
				Debug.LogError($"[RequireComponentsInChildren] {obj.name} не имеет дочерних объектов (требуется для {componentType.Name})");

			// Проверяем всех детей и внуков вниз по иерархии
			if (actualChildren.Count > 0)
			{
				foreach (Transform child in actualChildren)
				{
					foreach (var requiredType in requiredTypes)
						if (requiredType != null)
						{
							var hasComponent = child.GetComponent(requiredType) != null;
							if (!hasComponent)
							{
								if (requireAll)
									Debug.LogError($"[RequireComponentsInChildren] {child.name} (родитель: {obj.name}) не имеет компонента {requiredType.Name} (требуется для {componentType.Name})");
							}
						}
				}

				// Если requireAll = false, проверяем, что хотя бы 1 ребёнок имеет компонент
				if (!requireAll)
				{
					foreach (var requiredType in requiredTypes)
						if (requiredType != null)
						{
							var found = false;
							foreach (Transform child in actualChildren)
								if (child.GetComponent(requiredType) != null)
								{
									found = true;
									break;
								}

							if (!found)
								Debug.LogError($"[RequireComponentsInChildren] Ни один дочерний объект {obj.name} не имеет компонента {requiredType.Name} (требуется хотя бы 1 для {componentType.Name})");
						}
				}
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError($"[RequireComponentsInChildren] Ошибка при обработке GameObject '{obj?.name ?? "NULL"}': {ex.Message}");
		}
	}

	private static void ProcessParentRequirements(GameObject obj, System.Type componentType, System.Type[] requiredTypes, bool requireAll)
	{
		if (obj == null || obj.transform == null || requiredTypes == null || requiredTypes.Length == 0)
			return;

		try
		{
			var parents = new System.Collections.Generic.List<Transform>();

			// Собираем всех родителей вверх по иерархии
			var current = obj.transform.parent;
			while (current != null)
			{
				parents.Add(current);
				current = current.parent;
			}

			// Проверяем отсутствие родителей
			if (parents.Count == 0)
				Debug.LogError($"[RequireComponentsInParent] {obj.name} не имеет родительских объектов (требуется для {componentType.Name})");

			// Проверяем родителей вверх по иерархии
			if (parents.Count > 0)
			{
				foreach (Transform parent in parents)
				{
					foreach (var requiredType in requiredTypes)
						if (requiredType != null)
						{
							var hasComponent = parent.GetComponent(requiredType) != null;
							if (!hasComponent)
							{
								if (requireAll)
									Debug.LogError($"[RequireComponentsInParent] {parent.name} (ребёнок: {obj.name}) не имеет компонента {requiredType.Name} (требуется для {componentType.Name})");
							}
						}
				}

				// Если requireAll = false, проверяем, что хотя бы 1 родитель имеет компонент
				if (!requireAll)
				{
					foreach (var requiredType in requiredTypes)
						if (requiredType != null)
						{
							var found = false;
							foreach (Transform parent in parents)
								if (parent.GetComponent(requiredType) != null)
								{
									found = true;
									break;
								}

							if (!found)
								Debug.LogError($"[RequireComponentsInParent] Ни один родительский объект {obj.name} не имеет компонента {requiredType.Name} (требуется хотя бы 1 для {componentType.Name})");
						}
				}
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError($"[RequireComponentsInParent] Ошибка при обработке GameObject '{obj?.name ?? "NULL"}': {ex.Message}");
		}
	}
}