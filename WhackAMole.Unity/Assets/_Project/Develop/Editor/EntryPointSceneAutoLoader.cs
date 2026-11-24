using UnityEditor;
using UnityEditor.SceneManagement;

namespace _Project.Develop.Editor
{
    [InitializeOnLoad]
    public static class EntryPointSceneAutoLoader
    {
        private const string MenuPath = "Tools/WhackAMole/Play from Bootstrap";
        private const string EnabledKey = "WhackAMole.PlayFromBootstrap";
        
        private static bool IsEnabled => EditorPrefs.GetBool(EnabledKey, true);

        static EntryPointSceneAutoLoader()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }
        
        [MenuItem(MenuPath)]
        private static void Toggle()
        {
            EditorPrefs.SetBool(EnabledKey, !IsEnabled);
        }

        [MenuItem(MenuPath, true)]
        private static bool ToggleValidate()
        {
            Menu.SetChecked(MenuPath, IsEnabled);
            
            return true;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingEditMode)
                return;
            
            if (!IsEnabled)
            {
                EditorSceneManager.playModeStartScene = null;
                return;
            }

            EditorSceneManager.playModeStartScene = FindStartScene();
        }

        private static SceneAsset FindStartScene()
        {
            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled)
                    return AssetDatabase.LoadAssetAtPath<SceneAsset>(scene.path);
            }
            
            return null;
        }
    }
}