using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace SceneSwitcher
{
    public static class SceneSwitcherService
    {
        // Result of the last project scan. It is thrown away (set to null)
        // whenever a scene or a folder changes, see SceneListInvalidator below.
        static List<string> scenePathCache;

        // ---------- Current scene ----------

        public static string GetCurrentSceneName()
        {
            Scene scene = SceneManager.GetActiveScene();
            return string.IsNullOrEmpty(scene.name) ? "Untitled" : scene.name;
        }

        public static string GetCurrentScenePath()
        {
            return SceneManager.GetActiveScene().path;
        }

        // How many scenes are open besides the active one (additive scenes).
        public static int GetExtraSceneCount()
        {
            int count = SceneManager.sceneCount;
            return count > 1 ? count - 1 : 0;
        }

        // Fills the set with the paths of all scenes that are currently loaded.
        // The caller owns the set, so no new collection is created per call.
        public static void CollectLoadedScenePaths(HashSet<string> result)
        {
            result.Clear();

            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);

                if (scene.isLoaded && !string.IsNullOrEmpty(scene.path))
                    result.Add(scene.path);
            }
        }

        // ---------- All scenes in the project ----------

        // The list is cached, so opening the popup does not scan the project every time.
        // Treat it as read-only. A new list is created after a change, the old one is never edited.
        public static IReadOnlyList<string> GetAllScenePaths()
        {
            if (scenePathCache == null)
            {
                var paths = new List<string>();

                foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }))
                    paths.Add(AssetDatabase.GUIDToAssetPath(guid));

                paths.Sort(StringComparer.OrdinalIgnoreCase);
                scenePathCache = paths;
            }

            return scenePathCache;
        }

        internal static void InvalidateScenePathCache()
        {
            scenePathCache = null;
        }

        // ---------- Opening scenes ----------

        // Replaces everything that is open with this scene.
        public static void OpenScene(string path)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
                return;

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        }

        // Adds this scene next to the open ones. The active scene does not change,
        // and nothing needs to be saved because no scene is closed.
        public static void OpenSceneAdditive(string path)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            if (IsLoaded(path))
                return;

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
                return;

            EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
        }

        // Closes a scene that was added with OpenSceneAdditive.
        // The active scene is never closed from here.
        public static void CloseAdditiveScene(string path)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            Scene scene = SceneManager.GetSceneByPath(path);

            if (!scene.IsValid() || scene == SceneManager.GetActiveScene())
                return;

            if (!EditorSceneManager.SaveModifiedScenesIfUserWantsTo(new[] { scene }))
                return;

            EditorSceneManager.CloseScene(scene, true);
        }

        public static bool IsLoaded(string path)
        {
            Scene scene = SceneManager.GetSceneByPath(path);
            return scene.IsValid() && scene.isLoaded;
        }

        // ---------- Play from scene ----------

        public static string GetStartScenePath()
        {
            SceneAsset startScene = EditorSceneManager.playModeStartScene;
            return startScene == null ? "" : AssetDatabase.GetAssetPath(startScene);
        }

        public static void ToggleStartScene(string path)
        {
            if (GetStartScenePath() == path)
                EditorSceneManager.playModeStartScene = null;
            else
                EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
        }
    }

    // Clears the cached scene list when a scene file, or a folder (which may
    // contain scenes), is created, deleted, renamed or moved.
    class SceneListInvalidator : AssetPostprocessor
    {
        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            if (Touches(imported) || Touches(deleted) || Touches(moved) || Touches(movedFrom))
                SceneSwitcherService.InvalidateScenePathCache();
        }

        static bool Touches(string[] paths)
        {
            foreach (string path in paths)
            {
                if (path.EndsWith(".unity", StringComparison.OrdinalIgnoreCase) || !Path.HasExtension(path))
                    return true;
            }

            return false;
        }
    }
}