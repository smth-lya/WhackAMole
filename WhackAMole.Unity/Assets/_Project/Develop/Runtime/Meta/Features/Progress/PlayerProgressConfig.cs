using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Features.Progress
{
    [CreateAssetMenu(fileName = "PlayerProgressConfig", menuName = "Configs/PlayerProgressConfig")]
    public sealed class PlayerProgressConfig : ScriptableObject
    {
        [field: SerializeField] public int StartingGold { get; set; }
    }
}