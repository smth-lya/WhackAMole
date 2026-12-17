using _Project.Develop.Runtime.Gameplay.Features.Map;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Features.Progress
{
    [CreateAssetMenu(fileName = "GameplayProgressConfig", menuName = "Configs/GameplayProgressConfig")]
    public class GameplayProgressConfig : ScriptableObject
    {
        [field: Header("Карта")]
        [field: SerializeField] public int MapSize { get; private set; }
        [field: SerializeField] public float MapSpacing { get; private set; }
        [field: SerializeField] public Mole MolePrefab { get; private set; }
        
        
        [field: Header("Кроты")]
        [field: SerializeField] public int MaxMoles { get; private set; }
        [field: SerializeField] public float MoleLifetime { get; private set; }
        [field: SerializeField] public float MoleSpawnRate { get; private set; }
        [field: SerializeField] public int RewardForMole { get; private set; }
        [field: SerializeField] public int HitsToWin { get; private set; }

        
        [field: Header("Игрок")]
        [field: SerializeField] public int PlayerMaxHealth { get; private set; }
    }
}