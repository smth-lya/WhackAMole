using System;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.Map
{
    public class Mole : MonoBehaviour
    {
        private float _lifetime;

        public event Action Escaped;

        public bool IsActive => gameObject.activeSelf;

        public void Show(float lifetime)
        {
            _lifetime = lifetime;
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void Update()
        {
            _lifetime -= Time.deltaTime;

            if (_lifetime > 0)
                return;

            Hide();
            Escaped?.Invoke();
        }
    }
}
