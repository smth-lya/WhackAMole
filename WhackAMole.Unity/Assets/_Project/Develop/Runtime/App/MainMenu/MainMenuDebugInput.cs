using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Meta.Features.Economy;
using _Project.Develop.Runtime.Meta.Features.Progress;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.MainMenu
{
    public class MainMenuDebugInput : ITickable
    {
        private const int DebugIncome = 100;
        private const int DebugPrice = 50;
        
        private readonly GameNavigation _gameNavigation;
        private readonly WalletService _wallet;
        private readonly PlayerProgressService _playerProgressService;
        
        public MainMenuDebugInput(GameNavigation gameNavigation, WalletService wallet, PlayerProgressService playerProgressService)
        {
            _gameNavigation = gameNavigation;   
            _wallet = wallet;
            _playerProgressService = playerProgressService;
        }
        
        public void Tick()
        {
            var keyboard = Keyboard.current;
            
            if (keyboard == null)
                return;
            
            if (keyboard.spaceKey.wasPressedThisFrame)
                _gameNavigation.OpenGameplay();
            
            if (keyboard.gKey.wasPressedThisFrame)
            {
                _wallet.Add(CurrencyId.Gold, DebugIncome);
                
                Debug.Log($"Золото: {_wallet.Get(CurrencyId.Gold)}");
            }

            if (keyboard.hKey.wasPressedThisFrame)
            {
                var isSpent = _wallet.TrySpend(CurrencyId.Gold, DebugPrice);
                
                Debug.Log(isSpent
                    ? $"Потрачено {DebugPrice}, осталось {_wallet.Get(CurrencyId.Gold)}"
                    : $"Не хватает золота: {_wallet.Get(CurrencyId.Gold)}");
            }
            
            var levelNumber = SelectLevel(keyboard);

            if (levelNumber is { } value)
            {
                var isLevelOpen = value <= _playerProgressService.CurrentLevel;

                if (!isLevelOpen)
                {
                    Debug.Log($"Уровень {levelNumber} еще не открыт");
                    return;
                }
                
                _gameNavigation.OpenGameplay();
            }
        }

        private static int? SelectLevel(Keyboard keyboard)
        {
            if (keyboard.digit1Key.wasPressedThisFrame)
                return 1;
         
            if (keyboard.digit2Key.wasPressedThisFrame)
                return 2;
            
            if (keyboard.digit3Key.wasPressedThisFrame)
                return 3;
         
            if (keyboard.digit4Key.wasPressedThisFrame)
                return 4;
            
            if (keyboard.digit5Key.wasPressedThisFrame)
                return 5;
         
            if (keyboard.digit6Key.wasPressedThisFrame)
                return 6;
            
            if (keyboard.digit7Key.wasPressedThisFrame)
                return 7;
         
            if (keyboard.digit8Key.wasPressedThisFrame)
                return 8;
            
            if (keyboard.digit9Key.wasPressedThisFrame)
                return 9;
            
            return null;
        }
    }
}