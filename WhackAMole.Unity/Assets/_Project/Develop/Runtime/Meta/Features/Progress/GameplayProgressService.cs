using System;
using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.Gameplay.Features.Health;
using _Project.Develop.Runtime.Gameplay.Features.Hit;
using _Project.Develop.Runtime.Gameplay.Features.Map;
using _Project.Develop.Runtime.Meta.Features.Economy;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Meta.Features.Progress
{
    public sealed class GameplayProgressService : IInitializable, IDisposable
    {
        private readonly LevelConfig _config;
        
        private readonly PlayerProgressService _playerProgress;
        private readonly PlayerHealthService _health;
        private readonly GameplayWallet _wallet;
        private readonly HitService _hitService;
        private readonly MapService _mapService;

        private int _moleHits;

        public GameplayProgressService(
            GameplayArgs args,
            LevelConfig config,
            PlayerProgressService playerProgress,
            PlayerHealthService health,
            GameplayWallet wallet,
            HitService hitService,
            MapService mapService)
        {
            CurrentLevel = args.Level;
            _config = config;
            _playerProgress = playerProgress;
            _health = health;
            _wallet = wallet;
            _hitService = hitService;
            _mapService = mapService;
        }

        public int CurrentLevel { get; }
        public bool IsWon => _moleHits >= _config.HitsToWin;
        public bool IsLost => _health.Health <= 0;
        public bool IsFinished => IsWon || IsLost;

        public void Initialize()
        {
            _hitService.MoleHit += OnMoleHit;
            _mapService.MoleEscaped += OnMoleEscaped;
        }

        private void OnMoleEscaped()
        {
            if (IsFinished)
                return;

            _health.TakeDamage(_config.DamagePerEscapedMole);
            Debug.Log($"Крот спрятался. Осталось жизней: {_health.Health}");

            if (!IsLost)
                return;

            _mapService.Stop();
            _wallet.Clear();
            Debug.Log("Поражение. Space - повтор, Esc - меню.");
        }

        private void OnMoleHit()
        {
            if (IsFinished)
                return;

            _moleHits++;
            _wallet.Add(CurrencyId.Gold, _config.RewardForMole);

            var gold = _wallet.Get(CurrencyId.Gold);
            Debug.Log($"Попадания: {_moleHits}/{_config.HitsToWin}. Золото в забеге: {gold}");

            if (!IsWon)
                return;

            _mapService.Stop();
            _wallet.TransferToPlayer();
            _playerProgress.CompleteLevel(CurrentLevel);
            Debug.Log($"Уровень {CurrentLevel} пройден. Получено золота: {gold}. Space - меню.");
        }

        public void Dispose()
        {
            _hitService.MoleHit -= OnMoleHit;
            _mapService.MoleEscaped -= OnMoleEscaped;
        }
    }
}
