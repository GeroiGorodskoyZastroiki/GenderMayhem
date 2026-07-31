using VContainer;
using VContainer.Unity;

[RequireComponents(
	typeof(PlayerMovement),
	typeof(PlayerInputManager)
)]
public class PlayerLifetimeScope : CharacterLifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        base.Configure(builder);

        var movement = GetComponent<PlayerMovement>();
        builder.RegisterComponent(movement);
        builder.RegisterInstance(movement.StaticDataSO.Data).AsSelf().AsImplementedInterfaces();
        builder.RegisterInstance(movement.Data).AsSelf().AsImplementedInterfaces();


        var inputManager = GetComponent<PlayerInputManager>();
        builder.RegisterComponent(inputManager);
        builder.RegisterInstance(inputManager.Data).AsSelf().AsImplementedInterfaces();
        
        builder.RegisterComponentInHierarchy<CameraAimController>().UnderTransform(transform.parent);
    }
}
