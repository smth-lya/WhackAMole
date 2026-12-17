using _Project.Develop.Runtime.Infrastructure.ConfigsService;
using _Project.Develop.Runtime.Meta.Features.Progress;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Gameplay.Features.Map
{
    public sealed class MoleFactory
    {
        private readonly IObjectResolver _resolver;
        private readonly ConfigsProviderService _configsProvider;

        private GameplayProgressConfig _config;

        public MoleFactory(IObjectResolver resolver, ConfigsProviderService configsProvider)
        {
            _resolver = resolver;
            _configsProvider = configsProvider;
        }

        private GameplayProgressConfig Config
        {
            get
            {
                if (_config == null)
                    _config = _configsProvider.GetConfig<GameplayProgressConfig>();

                return _config;
            }
        }

        public Mole Create(Vector3 position, Quaternion rotation)
        {
            Object.Instantiate(Config.MolePlaceholder, position + Vector3.forward * 0.7f, rotation);

            var mole = _resolver.Instantiate(Config.MolePrefab, position, rotation);
            mole.Hide();
            return mole;
        }
    }
}
