using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Meta.Features.Progress;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.MainMenu
{
    public class MainMenuDebugInput : ITickable
    {
        private const int LevelKeyCount = 9;

        private readonly GameNavigation _gameNavigation;
        private readonly PlayerProgressService _playerProgress;
        private bool _isLoading;

        public MainMenuDebugInput(GameNavigation gameNavigation, PlayerProgressService playerProgress)
        {
            _gameNavigation = gameNavigation;
            _playerProgress = playerProgress;
        }

        public void Tick()
        {
            var keyboard = Keyboard.current;

            if (keyboard == null || _isLoading)
                return;

            for (var level = 1; level <= LevelKeyCount && level <= _playerProgress.LevelCount; level++)
            {
                var key = Key.Digit1 + (level - 1);
                if (!keyboard[key].wasPressedThisFrame)
                    continue;

                if (!_playerProgress.IsLevelOpen(level))
                {
                    Debug.Log($"Уровень {level} еще не открыт");
                    return;
                }

                _isLoading = true;
                _gameNavigation.OpenGameplay(new GameplayArgs { Level = level });
                return;
            }
        }
    }
}
