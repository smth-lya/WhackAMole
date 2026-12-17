using System;
using _Project.Develop.Runtime.Gameplay.Features.Map;

namespace _Project.Develop.Runtime.Gameplay.Features.Hit
{
    public sealed class HitService
    {
        private readonly MapService _map;

        public event Action MoleHit;

        public HitService(MapService map)
        {
            _map = map;
        }

        public void Hit(int cellNumber)
        {
            var mole = _map.Get(cellNumber);

            if (mole == null || !mole.IsActive)
                return;

            mole.Hide();
            MoleHit?.Invoke();
        }
    }
}
