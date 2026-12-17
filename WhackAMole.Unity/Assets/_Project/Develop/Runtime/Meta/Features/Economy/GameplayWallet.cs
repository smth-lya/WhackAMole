using System;
using System.Collections.Generic;

namespace _Project.Develop.Runtime.Meta.Features.Economy
{
    public sealed class GameplayWallet
    {
        private readonly Dictionary<CurrencyId, int> _amounts = new();

        public GameplayWallet()
        {
            foreach (CurrencyId currency in Enum.GetValues(typeof(CurrencyId)))
            {
                _amounts[currency] = 0;
            }
        }
        
        public int Get(CurrencyId currency) => _amounts[currency];
        
        public void Add(CurrencyId currency, int amount)
        {
            ValidateAmount(amount);
            
            _amounts[currency] = Get(currency) + amount;
        }

        private static void ValidateAmount(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive");
        }
    }
}