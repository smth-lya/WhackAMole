using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Meta.Features.Economy;
using _Project.Develop.Runtime.Meta.Features.Progress;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Bootstrap
{
    public sealed class AppBootstrap : IStartable
    {
        private const int TargetFrameRate = 60;

        private readonly GameNavigation _gameNavigation;
        private readonly ConfigsProviderService _configsProvider;
        
        private readonly WalletService _wallet;

        public AppBootstrap(GameNavigation gameNavigation, ConfigsProviderService configsProvider, WalletService wallet)
        {
            _gameNavigation = gameNavigation;
            _configsProvider = configsProvider;
            _wallet = wallet;
        }
        
        public void Start()
        {
            SetupApp();

            _configsProvider.Load();
            
            var config = _configsProvider.GetConfig<PlayerProgressConfig>();
            _wallet.Add(CurrencyId.Gold, config.StartingGold);
            
            _gameNavigation.OpenMainMenu();
        }

        private void SetupApp()
        {
            Application.targetFrameRate = TargetFrameRate;
            QualitySettings.vSyncCount = 0;
        }
    }
}
