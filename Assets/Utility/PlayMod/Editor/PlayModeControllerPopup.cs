using UnityEditor;
using UnityEngine;

namespace PlayModeController
{
    public class PlayModeControllerPopup : PopupWindowContent
    {
        static readonly Color OnColor = new Color(0.35f, 0.8f, 0.4f);
        static readonly Color OffColor = new Color(0.6f, 0.6f, 0.6f);

        const float WindowWidth = 260f;
        const float Padding = 10f;
        const float Gap = 4f;
        const float SectionGap = 8f;
        const float TitleHeight = 20f;
        const float RowHeight = 22f;
        const float ButtonHeight = 24f;
        const float StatusWidth = 40f;

        const float WindowHeight =
            Padding + TitleHeight + SectionGap +
            RowHeight + Gap + RowHeight + SectionGap +
            ButtonHeight + Padding;

        GUIStyle onStatusStyle;
        GUIStyle offStatusStyle;

        bool lastDomain;
        bool lastScene;

        public override Vector2 GetWindowSize() => new Vector2(WindowWidth, WindowHeight);

        public override void OnOpen()
        {
            onStatusStyle = CreateStatusStyle(OnColor);
            offStatusStyle = CreateStatusStyle(OffColor);

            lastDomain = PlayModeSettingsService.IsDomainReloadOn;
            lastScene = PlayModeSettingsService.IsSceneReloadOn;

            EditorApplication.update += RepaintIfSettingsChanged;
        }

        public override void OnClose() => EditorApplication.update -= RepaintIfSettingsChanged;

        static GUIStyle CreateStatusStyle(Color color)
        {
            var style = new GUIStyle(EditorStyles.boldLabel)
            {
                alignment = TextAnchor.MiddleRight
            };
            style.normal.textColor = color;
            return style;
        }

        // The settings can also change outside the popup (Project Settings),
        // so the popup watches them. It repaints only when a value really changed,
        // not on every editor update.
        void RepaintIfSettingsChanged()
        {
            bool domain = PlayModeSettingsService.IsDomainReloadOn;
            bool scene = PlayModeSettingsService.IsSceneReloadOn;

            if (domain == lastDomain && scene == lastScene)
                return;

            lastDomain = domain;
            lastScene = scene;

            if (editorWindow != null)
                editorWindow.Repaint();
        }

        public override void OnGUI(Rect rect)
        {
            float x = Padding;
            float y = Padding;
            float width = rect.width - Padding * 2f;

            GUI.Label(new Rect(x, y, width, TitleHeight), "Enter Play Mode Options", EditorStyles.boldLabel);
            y += TitleHeight + SectionGap;

            bool domain = PlayModeSettingsService.IsDomainReloadOn;
            bool newDomain = DrawToggle(new Rect(x, y, width, RowHeight), "Reload Domain", domain);
            if (newDomain != domain)
                PlayModeSettingsService.SetDomainReload(newDomain);
            y += RowHeight + Gap;

            bool scene = PlayModeSettingsService.IsSceneReloadOn;
            bool newScene = DrawToggle(new Rect(x, y, width, RowHeight), "Reload Scene", scene);
            if (newScene != scene)
                PlayModeSettingsService.SetSceneReload(newScene);
            y += RowHeight + SectionGap;

            DrawButtons(new Rect(x, y, width, ButtonHeight));
        }

        // Returns the value after the user's click. The caller saves it if it changed.
        bool DrawToggle(Rect rect, string label, bool current)
        {
            var toggleRect = new Rect(rect.x, rect.y, rect.width - StatusWidth, rect.height);
            var statusRect = new Rect(rect.xMax - StatusWidth, rect.y, StatusWidth, rect.height);

            bool value = EditorGUI.ToggleLeft(toggleRect, label, current);

            GUI.Label(statusRect, value ? "ON" : "OFF", value ? onStatusStyle : offStatusStyle);

            return value;
        }

        static void DrawButtons(Rect rect)
        {
            float buttonWidth = (rect.width - Gap) / 2f;

            var onRect = new Rect(rect.x, rect.y, buttonWidth, rect.height);
            var offRect = new Rect(rect.x + buttonWidth + Gap, rect.y, buttonWidth, rect.height);

            if (GUI.Button(onRect, "Both ON"))
                PlayModeSettingsService.SetBoth(true);

            if (GUI.Button(offRect, "Both OFF"))
                PlayModeSettingsService.SetBoth(false);
        }
    }
}