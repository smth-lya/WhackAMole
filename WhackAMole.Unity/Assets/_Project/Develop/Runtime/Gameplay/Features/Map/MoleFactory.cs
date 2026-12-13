using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.Map
{
    public sealed class MoleFactory
    {
        private readonly ConfigsProviderService _configsProvider;
        
        private MapConfig _mapConfig;
        
        public MoleFactory(ConfigsProviderService configsProvider)
        {
            _configsProvider = configsProvider;
        }

        private MapConfig MapConfig
        {
            get
            {
                if (_mapConfig == null)
                    _mapConfig = _configsProvider.GetConfig<MapConfig>();
                
                return _mapConfig;
            }
        }
        
        public GameObject Create(Vector3 position, Quaternion rotation) => Object.Instantiate(MapConfig.MolePrefab, position, rotation);
    }
}