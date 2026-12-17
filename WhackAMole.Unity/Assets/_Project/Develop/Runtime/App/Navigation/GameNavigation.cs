using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Infrastructure.SceneManagement;

namespace _Project.Develop.Runtime.App.Navigation
{
    public class GameNavigation
    {
        private readonly ConfigsProviderService _configsProvider;
        private readonly ISceneLoader _sceneLoader;
        
        private GameNavigationConfig _config;
        
        public GameNavigation(ConfigsProviderService configsProvider, ISceneLoader sceneLoader)
        {
            _configsProvider = configsProvider;
            _sceneLoader = sceneLoader;
        }

        private GameNavigationConfig Config
        {
            get
            {
                if (_config == null)
                    _config = _configsProvider.GetConfig<GameNavigationConfig>();
                
                return _config;
            }
        }

        public void OpenMainMenu() => _sceneLoader.Load(Config.MainMenuSceneKey);
        
        public void OpenGameplay(GameplayArgs args) => _sceneLoader.Load(Config.GameplaySceneKey, args);
    }
}