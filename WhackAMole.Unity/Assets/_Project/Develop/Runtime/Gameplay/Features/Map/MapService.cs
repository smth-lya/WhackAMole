using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using _Project.Develop.Runtime.Gameplay.Features.Health;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using UnityEngine;
using VContainer.Unity;
using Random = UnityEngine.Random;

namespace _Project.Develop.Runtime.Gameplay.Features.Map
{
    public sealed class MapService : ITickable
    {
        private readonly List<Mole> _map = new();

        private float _timer;
        private int[] _shuffleIndices;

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
            
            for (var i = 0; i < Config.MapSize * Config.MapSize; i++)
            {
                var position = new Vector3()
                {
                    x = (1 + Config.Spacing) * (i % Config.MapSize),
                    y = -(1 + Config.Spacing) * (i / Config.MapSize),
                    z = 0,
                };
                
                var mole = _moleFactory.Create(position, Quaternion.identity);
                
                _map.Add(mole);
            }

            _shuffleIndices = Enumerable.Range(0, _map.Count).ToArray();
            
            UpdateMap();
        }
        
        public Mole Get(int index)
        {
            if (index < 0 || index >= _map.Count)
                return null;
            
            return _map[index];
        }

        public void Tick()
        {
            _timer += Time.deltaTime;
            
            if (_timer < Config.SpawnRate)
                return;
            
            UpdateMap();
            
            _timer = 0;
        }

        
        private void UpdateMap()
        {
            var moleCount = Math.Min(Config.MoleCount, _map.Count);
            var shuffleBound = _map.Count;
            
            for (var i = 0; i < moleCount; i++)
            {
                var containsMole = Random.Range(0, shuffleBound);
                
                shuffleBound--;
                (_shuffleIndices[containsMole], _shuffleIndices[shuffleBound]) = (_shuffleIndices[shuffleBound], _shuffleIndices[containsMole]);
            }

            for (var i = 0; i < _map.Count; i++)
            {
                _map[_shuffleIndices[i]].SetActive(i >= shuffleBound);
            }
        }
    }
}