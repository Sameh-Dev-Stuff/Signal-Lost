using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// A serializable reference to a Scene that can be picked in the Inspector
/// and safely used at runtime -- including in a standalone build -- via
/// <see cref="SceneName"/> or <see cref="BuildIndex"/>.
///
/// How it works:
/// In the Editor, a direct reference to the Scene's SceneAsset drives the
/// Inspector field. Unity tracks that reference by GUID, so it survives
/// renames and moves. Every time this object is serialized (on save, on
/// entering Play Mode, and when building) <see cref="OnBeforeSerialize"/>
/// re-derives a plain string path from that reference. Only the string path
/// is needed at runtime, so this still works in a build, where SceneAsset
/// doesn't even exist.
/// </summary>
[Serializable]
public sealed class SceneReference : ISerializationCallbackReceiver
{
#if UNITY_EDITOR
    // Editor-only: what you actually drag/pick a Scene into. Runtime code
    // never touches this, so the Player build never needs UnityEditor.SceneAsset.
    [SerializeField] private SceneAsset sceneAsset;
#endif

    // The only field that needs to exist in a build. Kept in sync with
    // sceneAsset automatically -- see OnBeforeSerialize below.
    [SerializeField] private string scenePath = string.Empty;

    /// <summary>Full project path of the Scene, e.g. "Assets/Scenes/MainMenu.unity". Empty if nothing is assigned.</summary>
    public string ScenePath => scenePath;

    /// <summary>Scene name without extension, e.g. "MainMenu". Safe to pass to SceneManager.LoadScene(string). Empty if nothing is assigned.</summary>
    public string SceneName => string.IsNullOrEmpty(scenePath)
        ? string.Empty
        : Path.GetFileNameWithoutExtension(scenePath);

    /// <summary>
    /// The Scene's current Build Index, resolved live against Build Settings
    /// every time it's read. -1 if nothing is assigned, or the Scene isn't
    /// currently included and enabled in Build Settings.
    /// </summary>
    public int BuildIndex => string.IsNullOrEmpty(scenePath)
        ? -1
        : SceneUtility.GetBuildIndexByScenePath(scenePath);

    /// <summary>True if this reference currently points at a Scene that is included and enabled in Build Settings, and can be loaded.</summary>
    public bool IsValid => BuildIndex >= 0;

    /// <summary>
    /// Loads this Scene via SceneManager.LoadScene. Logs an error and does
    /// nothing if the reference isn't valid, so callers don't have to repeat
    /// the IsValid check everywhere.
    /// </summary>
    public void LoadScene(LoadSceneMode mode = LoadSceneMode.Single)
    {
        if (!IsValid)
        {
            Debug.LogError(string.IsNullOrEmpty(scenePath)
                ? "SceneReference.LoadScene() failed: no Scene is assigned."
                : $"SceneReference.LoadScene() failed: '{scenePath}' is not included/enabled in Build Settings.");
            return;
        }

        SceneManager.LoadScene(BuildIndex, mode);
    }

    public override string ToString() => string.IsNullOrEmpty(scenePath) ? "(None)" : SceneName;

    // --- ISerializationCallbackReceiver ---------------------------------
    // This is what keeps scenePath correct after a rename or move: it is
    // re-derived from the GUID-tracked sceneAsset reference every time Unity
    // serializes this object (Scene/Prefab save, entering Play Mode, and
    // building the Player), instead of being hand-typed once and going stale.

    public void OnBeforeSerialize()
    {
#if UNITY_EDITOR
        if (sceneAsset == null)
        {
            scenePath = string.Empty;
            return;
        }

        string currentPath = AssetDatabase.GetAssetPath(sceneAsset);
        if (currentPath != scenePath)
        {
            scenePath = currentPath;
        }
#endif
    }

    public void OnAfterDeserialize()
    {
        // Nothing to do here: scenePath already holds everything runtime code needs.
    }
}