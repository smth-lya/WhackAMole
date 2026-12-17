using _Project.Develop.Runtime.Meta.Features.Economy;
using _Project.Develop.Runtime.Meta.Features.Progress;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.MainMenu
{
    public class MainMenuBootstrap : IStartable
    {
        private readonly WalletService _wallet;
        private readonly PlayerProgressService _playerProgress;
        
        public MainMenuBootstrap(WalletService wallet, PlayerProgressService playerProgress)
        {
            _wallet = wallet;
            _playerProgress = playerProgress;
        }
        
        public void Start()
        {
            Debug.Log($"Главное меню. Золото: {_wallet.Get(CurrencyId.Gold)}");

            for (var level = 1; level <= _playerProgress.LevelCount; level++)
            {
                var status = _playerProgress.IsLevelOpen(level) ? "открыт" : "закрыт";
                Debug.Log($"Уровень {level} ({status})");
            }
        }
    }
}
