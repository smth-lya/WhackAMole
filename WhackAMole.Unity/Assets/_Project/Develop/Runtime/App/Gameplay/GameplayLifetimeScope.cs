using _Project.Develop.Runtime.Gameplay.Features.Health;
using _Project.Develop.Runtime.Gameplay.Features.Hit;
using _Project.Develop.Runtime.Gameplay.Features.Map;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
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
            InstallStartup(builder);
            InstallLevelConfig(builder);
            InstallGameplay(builder);
            InstallDebugInput(builder);
        }

        private void InstallStartup(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<GameplayBootstrap>();
        }

        private void InstallLevelConfig(IContainerBuilder builder)
        {
            builder.Register<LevelConfig>(resolver =>
            {
                var configsProvider = resolver.Resolve<ConfigsProviderService>();
                var config = configsProvider.GetConfig<GameplayProgressConfig>();
                var args = resolver.Resolve<GameplayArgs>();
                return config.Levels[args.Level - 1];
            }, Lifetime.Singleton);
        }

        private void InstallGameplay(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<MapService>().AsSelf();
            builder.Register<HitService>(Lifetime.Singleton);
            builder.Register<GameplayWallet>(Lifetime.Singleton);
            builder.Register<PlayerHealthService>(Lifetime.Singleton);
            builder.Register<MoleFactory>(Lifetime.Singleton);
            builder.RegisterEntryPoint<GameplayProgressService>().AsSelf();
        }

        private void InstallDebugInput(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<GameplayDebugInput>();
        }
    }
}
