using UnityEngine;
using VContainer;
using VContainer.Unity;

public class EnemyLifetimeScope : CharacterLifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        base.Configure(builder);

        // Регистрируем enemy-specific компонент
        builder.RegisterComponentInHierarchy<AIBehaviour>().UnderTransform(transform);
    }
}
