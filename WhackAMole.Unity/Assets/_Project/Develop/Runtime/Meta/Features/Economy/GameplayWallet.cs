using System;
using System.Collections.Generic;

namespace _Project.Develop.Runtime.Meta.Features.Economy
{
    public class GameplayWallet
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

        public bool CanAfford(CurrencyId currency, int amount)
        {
            ValidateAmount(amount);

            return Get(currency) >= amount;
        }

        public void Add(CurrencyId currency, int amount)
        {
            ValidateAmount(amount);
            
            _amounts[currency] = Get(currency) + amount;
        }

        public void Spend(CurrencyId currency, int amount)
        {
            if (!TrySpend(currency, amount))
                throw new InvalidOperationException($"Not enough {currency}: {Get(currency)} < {amount}");
        }
        
        public bool TrySpend(CurrencyId currency, int amount)
        {
            if (!CanAfford(currency, amount))
                return false;
            
            _amounts[currency] = Get(currency) - amount;
            
            return true;
        }

        private static void ValidateAmount(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive");
        }
    }
}