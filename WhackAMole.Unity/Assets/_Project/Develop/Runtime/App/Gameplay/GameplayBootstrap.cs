using _Project.Develop.Runtime.Gameplay.Features.Map;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public class GameplayBootstrap : IStartable
    {
        private readonly MapService _map;
        
        public GameplayBootstrap(MapService map)
        {
            _map = map;
        }
        
        public void Start()
        {
            SetupGameplay();
            
            _map.Load();
            
            Debug.Log("Уровень запущен");
        }

        private void SetupGameplay()
        {
        }
    }
}