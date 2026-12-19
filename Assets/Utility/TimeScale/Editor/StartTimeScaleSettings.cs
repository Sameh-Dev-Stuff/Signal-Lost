using UnityEditor;
using UnityEngine;

namespace TimeScaleController
{
    // The "Start Time Scale" setting: when it is ON, the game begins Play Mode with this time scale.
    //
    // It is applied ONE time, just before Play Mode starts (see TimeScaleToolbar), which is
    // before any of your game code runs. After that this class does nothing,
    // so your own scripts can set Time.timeScale whenever they want and they always win.
    public static class StartTimeScaleSettings
    {
        static readonly string EnabledKey = "TimeScaleController.StartScaleEnabled." + PlayerSettings.productGUID;
        static readonly string ValueKey = "TimeScaleController.StartScale." + PlayerSettings.productGUID;

        static bool loaded;
        static bool isEnabled;
        static float startScale = 1f;

        public static bool Enabled
        {
            get
            {
                EnsureLoaded();
                return isEnabled;
            }
            set
            {
                EnsureLoaded();

                if (isEnabled == value)
                    return;

                isEnabled = value;
                EditorPrefs.SetBool(EnabledKey, isEnabled);
            }
        }

        public static float Value
        {
            get
            {
                EnsureLoaded();
                return startScale;
            }
            set
            {
                EnsureLoaded();

                if (float.IsNaN(value))
                    return;

                float clamped = Mathf.Clamp(value, TimeScaleService.MinScale, TimeScaleService.MaxScale);

                if (Mathf.Approximately(startScale, clamped))
                    return;

                startScale = clamped;
                EditorPrefs.SetFloat(ValueKey, startScale);
            }
        }

        // Writes Time.timeScale directly. TimeScaleService.Set is not used here because
        // it only works while the game is already playing, and this runs just before that.
        public static void ApplyIfEnabled()
        {
            if (Enabled)
                Time.timeScale = Value;
        }

        static void EnsureLoaded()
        {
            if (loaded)
                return;

            loaded = true;
            isEnabled = EditorPrefs.GetBool(EnabledKey, false);
            startScale = Mathf.Clamp(EditorPrefs.GetFloat(ValueKey, 1f), TimeScaleService.MinScale, TimeScaleService.MaxScale);
        }
    }
}