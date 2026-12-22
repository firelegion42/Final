using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;
using VContainer.Unity;

public class GameScope : LifetimeScope
{
    [SerializeField] private GameObject[] _patrolPoints;
    [SerializeField] private BehaviourManager _enemy;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponentInHierarchy<InventoryGrid>();
        builder.RegisterComponentInHierarchy<InventoryManager>();

        builder.RegisterComponentInHierarchy<PlayerInput>();

        builder.RegisterComponentInHierarchy<Spawner>();

        builder.RegisterInstance(new PatrolPoints(_patrolPoints));

        builder.RegisterFactory<BehaviourManager>(container => () => container.Instantiate(_enemy), Lifetime.Singleton);
    }
}
