using System;
using System.Collections.Generic;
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
        private readonly List<Mole> _freeCells = new();

        private readonly ConfigsProviderService _configsProvider;
        private readonly LevelConfig _level;
        private readonly MoleFactory _moleFactory;

        private GameplayProgressConfig _config;
        private float _timer;
        private bool _isRunning;

        public event Action MoleEscaped;

        public MapService(MoleFactory moleFactory, ConfigsProviderService configsProvider, LevelConfig level)
        {
            _moleFactory = moleFactory;
            _configsProvider = configsProvider;
            _level = level;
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
            var size = Config.MapSize;
            var step = 1 + Config.MapSpacing;

            for (var i = 0; i < size * size; i++)
            {
                var position = new Vector3
                {
                    x = step * (i % size),
                    y = -step * (i / size),
                    z = 0,
                };
                
                var mole = _moleFactory.Create(position, Quaternion.identity);
                mole.Escaped += OnMoleEscaped;
                
                _map.Add(mole);
            }

            _isRunning = true;
            SpawnMole();
        }

        public Mole Get(int index)
        {
            if (index < 0 || index >= _map.Count)
                return null;

            return _map[index];
        }

        public void Tick()
        {
            if (!_isRunning)
                return;

            _timer += Time.deltaTime;

            if (_timer < _level.MoleSpawnRate)
                return;

            _timer -= _level.MoleSpawnRate;
            SpawnMole();
        }

        public void Stop()
        {
            _isRunning = false;

            foreach (var mole in _map)
                mole.Hide();
        }

        private void SpawnMole()
        {
            _freeCells.Clear();

            foreach (var mole in _map)
            {
                if (!mole.IsActive)
                    _freeCells.Add(mole);
            }

            if (_freeCells.Count == 0 || _map.Count - _freeCells.Count >= Config.MaxMoles)
                return;

            var index = Random.Range(0, _freeCells.Count);
            _freeCells[index].Show(_level.MoleLifetime);
        }

        private void OnMoleEscaped() => MoleEscaped?.Invoke();

        public void Dispose()
        {
            foreach (var mole in _map)
                mole.Escaped -= OnMoleEscaped;
        }
    }
}
