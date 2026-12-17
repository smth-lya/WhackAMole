using System;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public sealed class BuiltInSceneLoader : ISceneLoader
    {
        public void Load(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        public void Load<TArgs>(string sceneName, TArgs args)
        {
            var extraRegistrations = LifetimeScope.Enqueue(builder => builder.RegisterInstance(args));
            var loading = SceneManager.LoadSceneAsync(sceneName);

            loading.completed += _ => ((IDisposable)extraRegistrations).Dispose();
        }
    }
}