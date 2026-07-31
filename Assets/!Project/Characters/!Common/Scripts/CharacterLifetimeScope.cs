using UnityEngine;
using VContainer;
using VContainer.Unity;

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
[RequireComponentsInChildren(
    typeof(CharacterMeleeAttack),
    typeof(ColliderTriggerTagFilter)
)]
public abstract class CharacterLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        var itemManager = GetComponent<CharacterItemManager>();
        builder.RegisterComponent(itemManager);
        builder.RegisterInstance(itemManager.StaticDataSO.Data).AsSelf().AsImplementedInterfaces();

        var health = GetComponent<CharacterHealth>();
        builder.RegisterComponent(health);
        builder.RegisterInstance(health.StaticDataSO.Data).AsSelf().AsImplementedInterfaces();
        builder.RegisterInstance(health.Data).AsSelf().AsImplementedInterfaces();

        var stateController = GetComponent<CharacterStateController>();
        builder.RegisterComponent(stateController);
        builder.RegisterInstance(stateController.Data).AsSelf().AsImplementedInterfaces();
        
        builder.RegisterComponentInHierarchy<CharacterAnimatorController>().UnderTransform(transform);
        builder.Register<CharacterAnimatorControllerData>(Lifetime.Scoped).AsSelf().AsImplementedInterfaces();

        builder.RegisterComponentInHierarchy<CharacterCombat>().UnderTransform(transform);
        builder.Register<CharacterCombatData>(Lifetime.Scoped).AsSelf().AsImplementedInterfaces();
        
        builder.RegisterComponentInHierarchy<Rigidbody2D>().UnderTransform(transform);
        builder.RegisterComponentInHierarchy<Animator>().UnderTransform(transform);
        builder.RegisterComponentInHierarchy<AudioSource>().UnderTransform(transform);
        
        builder.RegisterComponentInHierarchy<CharacterBody>().UnderTransform(transform);
        builder.RegisterComponentInHierarchy<CharacterMeleeAttack>().UnderTransform(transform);
        builder.RegisterComponentInHierarchy<ColliderTriggerTagFilter>().UnderTransform(transform);
    }
}
