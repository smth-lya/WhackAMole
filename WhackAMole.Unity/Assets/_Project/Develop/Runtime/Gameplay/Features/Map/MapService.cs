using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using _Project.Develop.Runtime.Gameplay.Features.Health;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Meta.Features.Progress;
using UnityEngine;
using VContainer.Unity;
using Random = UnityEngine.Random;

namespace _Project.Develop.Runtime.Gameplay.Features.Map
{
    public sealed class MapService : ITickable, IDisposable
    {
        private readonly List<Mole> _map = new();

        private readonly ConfigsProviderService _configsProvider;
        private readonly MoleFactory _moleFactory;
        
        private GameplayProgressConfig _config;
        
        private float _timer;
        private int[] _shuffleIndices;
        
        public event Action<int> MolesEscaped;
        
        public MapService(MoleFactory moleFactory, ConfigsProviderService configsProvider)
        {
            _moleFactory = moleFactory;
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
        
        public void Load()
        {
            _map.Clear();
            
            for (var i = 0; i < Config.MapSize * Config.MapSize; i++)
            {
                var position = new Vector3()
                {
                    x = (1 + Config.MapSpacing) * (i % Config.MapSize),
                    y = -(1 + Config.MapSpacing) * (i / Config.MapSize),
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
            
            if (_timer < Config.MoleSpawnRate)
                return;
            
            UpdateMap();
            
            _timer = 0;
        }

        
        private void UpdateMap()
        {
            var moleCount = Math.Min(Config.MaxMoles, _map.Count);
            var shuffleBound = _map.Count;
            
            for (var i = 0; i < moleCount; i++)
            {
                var containsMole = Random.Range(0, shuffleBound);
                
                shuffleBound--;
                (_shuffleIndices[containsMole], _shuffleIndices[shuffleBound]) = (_shuffleIndices[shuffleBound], _shuffleIndices[containsMole]);
            }

            var count = 0;
            
            for (var i = 0; i < shuffleBound; i++)
            {
                if (_map[_shuffleIndices[i]].IsActive)
                {
                    count++;
                }
            }
            
            MolesEscaped?.Invoke(count);
            
            for (var i = 0; i < _map.Count; i++)
            {
                _map[_shuffleIndices[i]].SetActive(i >= shuffleBound);
            }
        }
        
        public void Dispose()
        {
            MolesEscaped = null;
        }
    }
}