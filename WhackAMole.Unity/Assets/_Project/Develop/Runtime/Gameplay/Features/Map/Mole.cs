using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.Map
{
    public class Mole : MonoBehaviour
    {
        public bool IsActive => gameObject.activeInHierarchy;
        
        public void SetActive(bool active)
        {
            gameObject.SetActive(active);
        }
        
    }
}