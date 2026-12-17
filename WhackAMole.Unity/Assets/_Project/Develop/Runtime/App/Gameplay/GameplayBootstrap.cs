using _Project.Develop.Runtime.Gameplay.Features.Map;
using _Project.Develop.Runtime.Meta.Features.Progress;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public class GameplayBootstrap : IStartable
    {
        private readonly MapService _map;
        private readonly GameplayArgs _args;
        private readonly LevelConfig _config;

        public GameplayBootstrap(MapService map, GameplayArgs args, LevelConfig config)
        {
            _map = map;
            _args = args;
            _config = config;
        }

        public void Start()
        {
            _map.Load();

            Debug.Log($"Уровень {_args.Level}. Цель: {_config.HitsToWin} попаданий. Жизни: {_config.PlayerMaxHealth}");
        }
    }
}
