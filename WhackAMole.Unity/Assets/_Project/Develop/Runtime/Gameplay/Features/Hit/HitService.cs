using _Project.Develop.Runtime.Gameplay.Features.Map;
using _Project.Develop.Runtime.Meta.Features.Economy;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.Hit
{
    public sealed class HitService
    {
        private readonly MapService _map;
        private readonly GameplayWallet _wallet;

        public HitService(MapService map, GameplayWallet wallet)
        {
            _map = map;
            _wallet = wallet;
        }
        
        public void Hit(int cellNumber)
        {
            var mole = _map.Get(cellNumber);

            if (mole != null && mole.IsActive)
            {
                _wallet.Add(CurrencyId.Gold, 1);
                mole.SetActive(false);
            }
        }
    }
}