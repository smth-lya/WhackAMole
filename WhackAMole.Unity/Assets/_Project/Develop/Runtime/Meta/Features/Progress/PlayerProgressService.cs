using _Project.Develop.Runtime.Infrastructure.ConfigsService;

namespace _Project.Develop.Runtime.Meta.Features.Progress
{
    public class PlayerProgressService
    {
        private readonly ConfigsProviderService _configsProvider;

        private GameplayProgressConfig _config;

        public PlayerProgressService(ConfigsProviderService configsProvider)
        {
            _configsProvider = configsProvider;
        }

        private GameplayProgressConfig Config
        {
            get
            {
                if (_config == null)
                    _config = _configsProvider.GetConfig<GameplayProgressConfig>();

                return _config;
            }
        }

        public int LevelCount => Config.Levels.Length;
        public int CurrentLevel { get; private set; } = 1;

        public bool IsLevelOpen(int level) => level >= 1 && level <= CurrentLevel && level <= LevelCount;

        public void CompleteLevel(int completedLevel)
        {
            if (completedLevel == CurrentLevel && CurrentLevel < LevelCount)
                CurrentLevel++;
        }
    }
}
