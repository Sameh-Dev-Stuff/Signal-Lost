using UnityEditor;
using UnityEngine;

namespace PlayModeController
{
    // Writes one message to the Console each time Play starts while
    // Reload Domain and/or Reload Scene is OFF. It only talks about what is OFF.
    // If both are ON, it writes nothing.
    [InitializeOnLoad]
    public static class PlayModeReloadNotice
    {
        const string Tag = "[Play Mode Options] ";

        // The first line of each message is a short summary, because the Console
        // list only shows the first lines. The details are in the bottom part of the Console.

        const string DomainOffTitle =
            "Reload Domain is OFF - static variables keep their old values.";

        const string SceneOffTitle =
            "Reload Scene is OFF - the scene is not loaded again from the disk.";

        const string BothOffTitle =
            "Reload Domain and Reload Scene are both OFF - Play starts faster, but old values can stay.";

        const string DomainOffDetails =
            "Reload Domain is OFF.\n" +
            "Unity did not restart your scripts when you pressed Play, so Play starts faster.\n" +
            "What this means for you:\n" +
            "- A static variable keeps the value it had at the end of your last Play. It does not go back to its start value.\n" +
            "- A static event keeps the listeners you added in your last Play (the functions that wait for that event).\n" +
            "If something looks wrong, set your static variables again when Play starts, or turn Reload Domain ON.";

        const string SceneOffDetails =
            "Reload Scene is OFF.\n" +
            "Unity did not load your scene again when you pressed Play. It only reset what you changed in it, so Play starts faster.\n" +
            "What this means for you:\n" +
            "- The start time you see is not the real start time of your built game.\n" +
            "- Some script variables (the ones Unity does not save) can keep the value they had when you stopped your last Play.\n" +
            "To test how your game really starts, turn Reload Scene ON.";

        static PlayModeReloadNotice()
        {
            // "-=" first, so the message can never be written twice by a double subscription.
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            // Only when Play has really started, not when it stops.
            if (state != PlayModeStateChange.EnteredPlayMode)
                return;

            bool domainOff = !PlayModeSettingsService.IsDomainReloadOn;
            bool sceneOff = !PlayModeSettingsService.IsSceneReloadOn;

            if (!domainOff && !sceneOff)
                return;

            string message;

            if (domainOff && sceneOff)
                message = Tag + BothOffTitle + "\n\n" + DomainOffDetails + "\n\n" + SceneOffDetails;
            else if (domainOff)
                message = Tag + DomainOffTitle + "\n\n" + DomainOffDetails;
            else
                message = Tag + SceneOffTitle + "\n\n" + SceneOffDetails;

            Debug.Log(message);
        }
    }
}