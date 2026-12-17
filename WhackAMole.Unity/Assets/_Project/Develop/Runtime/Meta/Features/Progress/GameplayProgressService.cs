using System;
using _Project.Develop.Runtime.Gameplay.Features.Hit;
using _Project.Develop.Runtime.Gameplay.Features.Map;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Meta.Features.Progress
{
    public sealed class GameplayProgressService : IInitializable, IDisposable
    {
        private readonly ConfigsProviderService _configsProvider;
        private readonly PlayerProgressService _playerProgress;
        
        private readonly HitService _hitService;
        private readonly MapService _mapService;
        
        private GameplayProgressConfig _config;

        private int _moleHits;
        
        public GameplayProgressService(
            ConfigsProviderService configsProvider,
            PlayerProgressService playerProgress,
            HitService hitService, 
            MapService mapService)
        {
            _hitService = hitService;
            _configsProvider = configsProvider;
            _playerProgress = playerProgress;
            _mapService = mapService;
        }

        public int CurrentLevel { get; private set; } = 1;
        
        public int Health { get; private set; }
        
        private GameplayProgressConfig Config
        {
            get
            {
                if (_config == null)
                    _config = _configsProvider.GetConfig<GameplayProgressConfig>();
                
                return _config;
            }
        }
        
        public void Initialize()
        {
            _hitService.MoleHit += OnMoleHit;
            _mapService.MolesEscaped += OnMolesEscaped;
        }

        private void OnMolesEscaped(int count)
        {
            if (count <= 0)
                return;
            
            Health = Math.Min(0, Health - count);

            if (Health == 0)
            {
                Debug.Log("Проиграли!");
            }
        }

        private void OnMoleHit()
        {
            _moleHits++;

            if (_moleHits >= Config.HitsToWin)
            {
                _playerProgress.CompleteLevel(CurrentLevel);
                CompleteLevel(CurrentLevel);
            }
        }
        
        private void CompleteLevel(int completedLevel)
        {
            Debug.Log($"Level {completedLevel} has been completed.");
        }


        public void Dispose()
        {
            _hitService.MoleHit -= OnMoleHit;
            _mapService.MolesEscaped -= OnMolesEscaped;
        }
    }
}