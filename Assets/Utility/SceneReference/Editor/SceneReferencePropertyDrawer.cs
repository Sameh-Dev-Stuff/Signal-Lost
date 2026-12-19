#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Inspector UI for SceneReference: an Object field restricted to Scene
/// assets (acts as Unity's native asset picker), plus a warning -- with a
/// one-click fix -- if the selected Scene isn't currently included and
/// enabled in Build Settings.
/// </summary>
[CustomPropertyDrawer(typeof(SceneReference))]
public class SceneReferencePropertyDrawer : PropertyDrawer
{
    private const float Spacing = 2f;
    private const float ButtonWidth = 90f;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        SerializedProperty sceneAssetProp = property.FindPropertyRelative("sceneAsset");
        SerializedProperty scenePathProp = property.FindPropertyRelative("scenePath");

        // Self-heal: if the Object reference was lost (e.g. a bad merge)
        // but the path is still valid, recover the reference from the path.
        if (sceneAssetProp.objectReferenceValue == null && !string.IsNullOrEmpty(scenePathProp.stringValue))
        {
            SceneAsset recovered = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePathProp.stringValue);
            if (recovered != null)
            {
                sceneAssetProp.objectReferenceValue = recovered;
            }
        }

        EditorGUI.BeginProperty(position, label, property);

        Rect fieldRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);

        EditorGUI.BeginChangeCheck();
        var pickedScene = (SceneAsset)EditorGUI.ObjectField(fieldRect, label, sceneAssetProp.objectReferenceValue, typeof(SceneAsset), false);
        if (EditorGUI.EndChangeCheck())
        {
            sceneAssetProp.objectReferenceValue = pickedScene;
            scenePathProp.stringValue = pickedScene != null ? AssetDatabase.GetAssetPath(pickedScene) : string.Empty;
        }

        DrawBuildSettingsWarningIfNeeded(position, fieldRect, scenePathProp.stringValue);

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        string scenePath = property.FindPropertyRelative("scenePath").stringValue;
        float height = EditorGUIUtility.singleLineHeight;

        if (NeedsBuildSettingsWarning(scenePath))
        {
            height += Spacing + EditorGUIUtility.singleLineHeight * 2f;
        }

        return height;
    }

    private static bool NeedsBuildSettingsWarning(string scenePath)
    {
        // GetBuildIndexByScenePath returns -1 when the Scene is unassigned,
        // not in Build Settings, or present but disabled there.
        return !string.IsNullOrEmpty(scenePath) && SceneUtility.GetBuildIndexByScenePath(scenePath) < 0;
    }

    private static void DrawBuildSettingsWarningIfNeeded(Rect position, Rect fieldRect, string scenePath)
    {
        if (!NeedsBuildSettingsWarning(scenePath))
        {
            return;
        }

        float warningHeight = EditorGUIUtility.singleLineHeight * 2f;
        Rect warnRect = new Rect(position.x, fieldRect.yMax + Spacing, position.width - ButtonWidth - Spacing, warningHeight);
        EditorGUI.HelpBox(warnRect, "Not in Build Settings. This Scene will fail to load in a build.", MessageType.Warning);

        Rect buttonRect = new Rect(warnRect.xMax + Spacing, warnRect.y, ButtonWidth, warningHeight);
        if (GUI.Button(buttonRect, "Add to Build"))
        {
            AddSceneToBuildSettings(scenePath);
        }
    }

    private static void AddSceneToBuildSettings(string scenePath)
    {
        var scenes = EditorBuildSettings.scenes.ToList();
        if (scenes.Any(s => s.path == scenePath))
        {
            return;
        }

        scenes.Add(new EditorBuildSettingsScene(scenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
#endif