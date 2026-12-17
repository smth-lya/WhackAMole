using System;
using System.Collections.Generic;

namespace _Project.Develop.Runtime.Meta.Features.Economy
{
    public sealed class GameplayWallet
    {
        private readonly Dictionary<CurrencyId, int> _amounts = new();

        private readonly WalletService _playerWallet;

        public GameplayWallet(WalletService playerWallet)
        {
            _playerWallet = playerWallet;
            Clear();
        }

        public void TransferToPlayer()
        {
            foreach (var amount in _amounts)
                _playerWallet.Add(amount.Key, amount.Value);

            Clear();
        }

        public void Clear()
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
