using _Project.Develop.Runtime.Gameplay.Features.Map;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public class GameplayBootstrap : IStartable
    {
        private readonly MapService _map;
        private readonly GameplayArgs _args;
        
        public GameplayBootstrap(MapService map, GameplayArgs args)
        {
            _map = map;
            _args = args;
        }
        
        public void Start()
        {
            SetupGameplay();
            
            _map.Load();
            
            Debug.Log($"Уровень {_args.Level} запущен");
        }

        private void SetupGameplay()
        {
        }
    }
}