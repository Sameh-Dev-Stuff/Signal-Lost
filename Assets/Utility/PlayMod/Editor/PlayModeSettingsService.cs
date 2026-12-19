using UnityEditor;

namespace PlayModeController
{
    public static class PlayModeSettingsService
    {
        const EnterPlayModeOptions DomainFlag = EnterPlayModeOptions.DisableDomainReload;
        const EnterPlayModeOptions SceneFlag = EnterPlayModeOptions.DisableSceneReload;

        public static bool IsDomainReloadOn => IsReloadOn(DomainFlag);
        public static bool IsSceneReloadOn => IsReloadOn(SceneFlag);

        public static void SetDomainReload(bool on) => SetReload(DomainFlag, on);
        public static void SetSceneReload(bool on) => SetReload(SceneFlag, on);

        // Both flags are changed in one write, so the settings are saved once, not twice.
        public static void SetBoth(bool on) => SetReload(DomainFlag | SceneFlag, on);

        static bool IsReloadOn(EnterPlayModeOptions disableFlag)
        {
            if (!EditorSettings.enterPlayModeOptionsEnabled)
                return true;

            return (EditorSettings.enterPlayModeOptions & disableFlag) == 0;
        }

        // "disableFlags" can be one flag or several. "on" means reloading stays ON,
        // so the matching "Disable..." flags are cleared. "off" sets them.
        static void SetReload(EnterPlayModeOptions disableFlags, bool on)
        {
            bool enabled = EditorSettings.enterPlayModeOptionsEnabled;

            var current = enabled
                ? EditorSettings.enterPlayModeOptions
                : EnterPlayModeOptions.None;

            var options = on ? current & ~disableFlags : current | disableFlags;

            // Do not touch the settings asset when nothing changed.
            if (!enabled || options != current)
                EditorSettings.enterPlayModeOptions = options;

            if (!on && !enabled)
                EditorSettings.enterPlayModeOptionsEnabled = true;
        }
    }
}