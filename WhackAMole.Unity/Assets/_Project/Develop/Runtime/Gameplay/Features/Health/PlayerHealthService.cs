using System;
using _Project.Develop.Runtime.Meta.Features.Progress;

namespace _Project.Develop.Runtime.Gameplay.Features.Health
{
    public sealed class PlayerHealthService
    {
        public PlayerHealthService(LevelConfig config)
        {
            Health = config.PlayerMaxHealth;
        }

        public int Health { get; private set; }

        public void TakeDamage(int damage)
        {
            if (damage < 0)
                return;

            Health = Math.Max(0, Health - damage);
        }
    }
}
