using System;
using _Project.Develop.Runtime.Gameplay.Features.Map;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Features.Progress
{
    [CreateAssetMenu(fileName = "GameplayProgressConfig", menuName = "Configs/GameplayProgressConfig")]
    public class GameplayProgressConfig : ScriptableObject
    {
        [field: Header("Карта")]
        [field: SerializeField, Range(1, 3)] public int MapSize { get; private set; }
        [field: SerializeField] public float MapSpacing { get; private set; }
        [field: SerializeField] public Mole MolePrefab { get; private set; }
        [field: SerializeField] public GameObject MolePlaceholder { get; private set; }
        [field: SerializeField, Min(1)] public int MaxMoles { get; private set; }

        [field: Header("Уровни")]
        [field: SerializeField] public LevelConfig[] Levels { get; private set; }
    }

    [Serializable]
    public sealed class LevelConfig
    {
        [field: SerializeField, Min(1)] public int HitsToWin { get; private set; }
        [field: SerializeField, Min(1)] public int PlayerMaxHealth { get; private set; }
        [field: SerializeField, Min(1)] public int DamagePerEscapedMole { get; private set; } = 1;
        [field: SerializeField, Min(0.1f)] public float MoleSpawnRate { get; private set; }
        [field: SerializeField, Min(0.1f)] public float MoleLifetime { get; private set; }
        [field: SerializeField, Min(0)] public int RewardForMole { get; private set; }
    }
}
