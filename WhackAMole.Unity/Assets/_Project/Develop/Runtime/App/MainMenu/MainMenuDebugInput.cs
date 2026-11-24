using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Meta.Features.Economy;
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
        
        public MainMenuDebugInput(GameNavigation gameNavigation, WalletService wallet)
        {
            _gameNavigation = gameNavigation;   
            _wallet = wallet;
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
        }
    }
}