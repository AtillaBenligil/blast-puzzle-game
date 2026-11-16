using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace DreamCase.EditorTools
{
    /// <summary>
    /// Makes pressing Play always start at MainScene, whichever scene is open in the editor,
    /// and opens MainScene when the project loads with no scene (as it does on a fresh clone).
    /// </summary>
    [InitializeOnLoad]
    public static class PlayFromMainScene
    {
        private const string MainScenePath = "Assets/Scenes/MainScene.unity";

        static PlayFromMainScene()
        {
            // Asset loading is not available yet inside the static constructor, so wait one editor tick.
            EditorApplication.delayCall += OnEditorLoaded;

            // The setting is lost if the scene asset is re-created, so it is renewed right before every Play.
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.ExitingEditMode) SetStartScene();
            };
        }

        /// <summary>Points the editor's play mode start scene at MainScene.</summary>
        public static void SetStartScene()
        {
            var mainScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(MainScenePath);
            if (mainScene != null) EditorSceneManager.playModeStartScene = mainScene;
        }

        private static void OnEditorLoaded()
        {
            SetStartScene();

            Scene active = SceneManager.GetActiveScene();
            bool untitled = string.IsNullOrEmpty(active.path);
            if (untitled && !active.isDirty && !EditorApplication.isPlayingOrWillChangePlaymode
                && AssetDatabase.LoadAssetAtPath<SceneAsset>(MainScenePath) != null)
            {
                EditorSceneManager.OpenScene(MainScenePath);
            }
        }
    }
}
