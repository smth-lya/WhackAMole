using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Bootstrap
{
    public sealed class AppBootstrap : IStartable
    {
        private const int TargetFrameRate = 60;

        private readonly GameNavigation _gameNavigation;
        private readonly ConfigsProviderService _configsProvider;
        
        public AppBootstrap(GameNavigation gameNavigation, ConfigsProviderService configsProvider)
        {
            _gameNavigation = gameNavigation;
            _configsProvider = configsProvider;
        }
        
        public void Start()
        {
            SetupApp();
            
            _configsProvider.Load();
            _gameNavigation.OpenMainMenu();
        }

        private void SetupApp()
        {
            Application.targetFrameRate = TargetFrameRate;
            QualitySettings.vSyncCount = 0;
        }
    }
}
