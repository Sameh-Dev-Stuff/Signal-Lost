using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Minimal example of using SceneReference. This is not part of the
/// SceneReference system itself -- feel free to delete, rename, or adapt it.
/// </summary>
public class SceneLoaderExample : MonoBehaviour
{
    [SerializeField] private SceneReference targetScene;

    private void Start()
    {
        LoadTargetSceneSafely();
    }

    // Hook this up to, e.g., a UI Button's OnClick event.
    public void LoadTargetScene()
    {
        if (!targetScene.IsValid)
        {
            Debug.LogWarning($"{name}: targetScene is not set, or is not included/enabled in Build Settings.", this);
            return;
        }

        SceneManager.LoadScene(targetScene.SceneName);
    }

    // Equivalent to the above, using the Build Index instead of the name.
    // More robust than SceneName if two Scenes in different folders could
    // ever share the same file name.
    private void LoadTargetSceneByIndex()
    {
        if (targetScene.IsValid)
        {
            SceneManager.LoadScene(targetScene.BuildIndex);
        }
    }

    // Or skip the manual IsValid check entirely -- SceneReference.LoadScene()
    // does it for you and logs via Debug.LogError if something's wrong.
    private void LoadTargetSceneSafely()
    {
        targetScene.LoadScene();
    }
}