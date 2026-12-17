using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Meta.Features.Progress;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.Map
{
    public sealed class MoleFactory
    {
        private readonly ConfigsProviderService _configsProvider;
        
        private GameplayProgressConfig _mapConfig;
        
        public MoleFactory(ConfigsProviderService configsProvider)
        {
            _configsProvider = configsProvider;
        }

        private GameplayProgressConfig Config
        {
            get
            {
                if (_mapConfig == null)
                    _mapConfig = _configsProvider.GetConfig<GameplayProgressConfig>();
                
                return _mapConfig;
            }
        }
        
        public Mole Create(Vector3 position, Quaternion rotation) => Object.Instantiate(Config.MolePrefab, position, rotation);
    }
}