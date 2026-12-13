using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Gameplay.Features.Hit;
using _Project.Develop.Runtime.Meta.Features.Progress;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public class GameplayDebugInput : ITickable
    {
        private readonly GameNavigation _gameNavigation;
        private readonly PlayerProgressService _playerProgress;
        private readonly HitService _hitService;
        
        public GameplayDebugInput(GameNavigation gameNavigation, PlayerProgressService playerProgress, HitService hitService)
        {
            _gameNavigation = gameNavigation;   
            _playerProgress = playerProgress;
            _hitService = hitService;
        }
        
        public void Tick()
        {
            var keyboard = Keyboard.current;
            
            if (keyboard == null)
                return;
            
            if (keyboard.spaceKey.wasPressedThisFrame)
                _gameNavigation.OpenMainMenu();
                
            if (keyboard.wKey.wasPressedThisFrame)
                CompleteLevel();
            
            var key = PressedKeyButton(keyboard);

            if (key is { } value) 
            {
                _hitService.Hit(value - 1);
            }
        }

        private void CompleteLevel()
        {
            _playerProgress.CompleteLevel(_playerProgress.CurrentLevel);
            
            Debug.Log($"Победа: текущий уровень {_playerProgress.CurrentLevel}");
            
            _gameNavigation.OpenMainMenu();
        }
        
        int? PressedKeyButton(Keyboard keyboard)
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