using UnityEngine;
using VContainer;
using VContainer.Unity;

[RequireComponent(typeof(Concrete2))]
public class TestLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        var con2 = GetComponent<Concrete2>();
        builder.RegisterInstance(con2.SO.Data).AsSelf().AsImplementedInterfaces();
        builder.RegisterInstance(con2.InstanceData).AsSelf().AsImplementedInterfaces();
    }
}
