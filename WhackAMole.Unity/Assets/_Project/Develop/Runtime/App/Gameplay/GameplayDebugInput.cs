using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Gameplay.Features.Hit;
using _Project.Develop.Runtime.Meta.Features.Progress;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public class GameplayDebugInput : ITickable
    {
        private readonly GameNavigation _gameNavigation;
        private readonly GameplayProgressService _progress;
        private readonly HitService _hitService;
        private bool _isLoading;

        public GameplayDebugInput(GameNavigation gameNavigation, GameplayProgressService progress, HitService hitService)
        {
            _gameNavigation = gameNavigation;
            _progress = progress;
            _hitService = hitService;
        }

        public void Tick()
        {
            var keyboard = Keyboard.current;

            if (keyboard == null || _isLoading)
                return;

            if (!_progress.IsFinished)
            {
                HandleHit(keyboard);
                return;
            }

            if (_progress.IsWon)
            {
                HandleVictory(keyboard);
                return;
            }

            HandleDefeat(keyboard);
        }

        private void HandleHit(Keyboard keyboard)
        {
            for (var i = 0; i < 9; i++)
            {
                if (keyboard[Key.Digit1 + i].wasPressedThisFrame)
                    _hitService.Hit(i);
            }
        }

        private void HandleVictory(Keyboard keyboard)
        {
            if (keyboard.spaceKey.wasPressedThisFrame)
                OpenMainMenu();
        }

        private void HandleDefeat(Keyboard keyboard)
        {
            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                _isLoading = true;
                _gameNavigation.OpenGameplay(new GameplayArgs { Level = _progress.CurrentLevel });
            }
            else if (keyboard.escapeKey.wasPressedThisFrame)
            {
                OpenMainMenu();
            }
        }

        private void OpenMainMenu()
        {
            _isLoading = true;
            _gameNavigation.OpenMainMenu();
        }
    }
}
