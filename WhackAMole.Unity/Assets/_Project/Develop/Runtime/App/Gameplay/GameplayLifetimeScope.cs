using _Project.Develop.Runtime.Gameplay.Features.Health;
using _Project.Develop.Runtime.Gameplay.Features.Hit;
using _Project.Develop.Runtime.Gameplay.Features.Map;
using _Project.Develop.Runtime.Meta.Features.Economy;
using _Project.Develop.Runtime.Meta.Features.Progress;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public class GameplayLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<GameplayBootstrap>();
            builder.RegisterEntryPoint<GameplayDebugInput>();
            builder.RegisterEntryPoint<MapService>().AsSelf();
            builder.Register<HitService>(Lifetime.Singleton);
            builder.Register<GameplayWallet>(Lifetime.Singleton);
            builder.Register<PlayerHealthService>(Lifetime.Singleton);
            builder.Register<MoleFactory>(Lifetime.Singleton);
            builder.RegisterEntryPoint<GameplayProgressService>().AsSelf();
        }
    }
}