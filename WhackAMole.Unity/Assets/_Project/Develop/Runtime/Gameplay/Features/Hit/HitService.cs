using System;
using _Project.Develop.Runtime.Gameplay.Features.Map;
using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Meta.Features.Economy;
using _Project.Develop.Runtime.Meta.Features.Progress;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.Hit
{
    public sealed class HitService
    {
        private readonly MapService _map;
        private readonly GameplayWallet _wallet;
        private readonly ConfigsProviderService _configsProvider;

        private GameplayProgressConfig _config;

        public event Action MoleHit;
        
        public HitService(MapService map, GameplayWallet wallet, ConfigsProviderService configsProvider)
        {
            _map = map;
            _wallet = wallet;
            _configsProvider = configsProvider;
        }

        public GameplayProgressConfig Config
        {
            get
            {
                if (_config == null)
                    _config = _configsProvider.GetConfig<GameplayProgressConfig>();
                
                return _config;
            }
        }
        
        public void Hit(int cellNumber)
        {
            var mole = _map.Get(cellNumber);

            if (mole != null && mole.IsActive)
            {
                mole.SetActive(false);
                
                _wallet.Add(CurrencyId.Gold, Config.RewardForMole);
                Debug.Log($"Золото в забеге: {_wallet.Get(CurrencyId.Gold)}");
                
                MoleHit?.Invoke();
            }
        }
    }
}