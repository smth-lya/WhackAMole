namespace _Project.Develop.Runtime.Infrastructure.SceneManagement
{
    public interface ISceneLoader
    {
        void Load(string sceneName);

        void Load<TArgs>(string sceneName, TArgs args);
    }
}