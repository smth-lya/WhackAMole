namespace _Project.Develop.Runtime.Gameplay.Features.Health
{
    public sealed class PlayerHealthService
    {
        private const int MaxHealth = 3;

        public int Health { get; private set; } = MaxHealth;

        public void TakeDamage(int damage)
        {
            if (damage < 0)
                return;
            
            Health -= damage;
        }
    }
}