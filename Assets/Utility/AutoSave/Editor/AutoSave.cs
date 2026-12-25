#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using UnityEditor;

namespace AutoSaveUtility
{   
    [InitializeOnLoad]
    public class AutoSave
    {
        private static readonly List<Scene> DirtyScenes = new List<Scene>();
        private const double SaveTimeInterval = 60f;
        private static double _nextSaveTime;
        static AutoSave()
        {
            EditorApplication.update += SaveAutomatically;
        }

        private static void SaveAutomatically()
        {
            double time = EditorApplication.timeSinceStartup;
            if (!HasAnyUnsavedScenes() || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                _nextSaveTime = time + SaveTimeInterval;
                return;
            }

            if (time < _nextSaveTime ) return;
        
            _nextSaveTime = time + SaveTimeInterval;
        
            foreach (Scene scene in DirtyScenes)
            {
                EditorSceneManager.SaveScene(scene);
            }
        
            AssetDatabase.SaveAssets();
        }

        private static bool HasAnyUnsavedScenes()
        {
            DirtyScenes.Clear();
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded && scene.isDirty && !string.IsNullOrEmpty(scene.path))
                {
                    DirtyScenes.Add(scene);
                }
            }
        
            return DirtyScenes.Count > 0;
        }
    }
}
#endif