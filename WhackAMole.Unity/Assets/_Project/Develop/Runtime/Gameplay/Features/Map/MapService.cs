using System.Collections.Generic;
using _Project.Develop.Runtime.Gameplay.Features.Health;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Gameplay.Features.Map
{
    public sealed class MapService : ITickable
    {
        private readonly List<bool> _map = new();

        private float _timer;

        private readonly PlayerHealthService _playerHealthService;
        
        private readonly MoleFactory _moleFactory;
        private readonly ConfigsProviderService _configsProvider;

        private MapConfig _mapConfig;
        
        public MapService(PlayerHealthService playerHealthService, MoleFactory moleFactory, ConfigsProviderService configsProvider)
        {
            _playerHealthService = playerHealthService;
            _moleFactory = moleFactory;
            _configsProvider = configsProvider;
        }
        
        private MapConfig Config
        {
            get
            {
                if (_mapConfig == null)
                    _mapConfig = _configsProvider.GetConfig<MapConfig>();
                
                return _mapConfig;
            }
        }
        
        public void Load()
        {
            _map.Clear();
            _map.AddRange(new bool[Config.MapSize * Config.MapSize]);

            for (var i = 0; i < _map.Count; i++)
            {
                var position = new Vector3()
                {
                    x = (1 + Config.Spacing) * (i % Config.MapSize),
                    y = (1 + Config.Spacing) * (i / Config.MapSize),
                    z = 0,
                };
                
                var mole = _moleFactory.Create(position, Quaternion.identity);
            }
        }
        
        public IReadOnlyList<bool> Get()
        {
            return _map;
        }

        public void ToggleCell(int cellNumber)
        {
            _map[cellNumber] = !_map[cellNumber];
        }

        public bool GetCell(int cellNumber)
        {
            return _map[cellNumber];
        }

        public void Tick()
        {
            _timer += Time.deltaTime;
            
            if (_timer < 5)
                return;
            
            RandomizeMolesState();
            
            _timer = 0;
        }

        private void RandomizeMolesState()
        {
            for (int i = 0; i < _map.Count; i++)
            {
                var newState = Random.value > 0.5f;

                if (_map[i] && !newState)
                {
                    _playerHealthService.TakeDamage(1);
                }

                _map[i] = newState;
            }
        }
    }
}