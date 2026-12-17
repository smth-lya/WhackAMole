using System;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Meta.Features.Progress;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.Map
{
    public class Mole : MonoBehaviour
    {
        private readonly ConfigsProviderService _configsProvider;
        
        private float _lifetime;
        private GameplayProgressConfig _config;
        
        public Mole(ConfigsProviderService configsProvider)
        {
            _lifetime = 0;
        }
        
        public bool IsActive => gameObject.activeInHierarchy;

        private GameplayProgressConfig Config
        {
            get
            {
                if (_config == null)
                    _config = _configsProvider.GetConfig<GameplayProgressConfig>();
                    
                return _config;
            }
        }
        
        
        public void SetActive(bool active)
        {
            gameObject.SetActive(active);
            
            if (active)
                _lifetime = Config.MoleLifetime;
        }

        private void Update()
        {
            if (_lifetime <= 0)
                return;
            
            _lifetime -= Time.deltaTime;
        }
    }
}