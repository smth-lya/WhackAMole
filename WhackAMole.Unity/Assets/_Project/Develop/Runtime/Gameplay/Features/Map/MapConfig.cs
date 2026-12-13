using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.Map
{
    [CreateAssetMenu(fileName = "MapConfig", menuName = "Configs/MapConfig")]
    public sealed class MapConfig : ScriptableObject
    {
        [field: SerializeField] public float Spacing { get; private set; }
        [field: SerializeField] public int MapSize { get; private set; }
        [field: SerializeField] public int MoleCount { get; private set; }
        [field: SerializeField] public float SpawnRate { get; private set; }
        [field: SerializeField] public Mole MolePrefab { get; private set; }
        
    }
}