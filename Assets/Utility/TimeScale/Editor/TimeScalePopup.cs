using UnityEditor;
using UnityEngine;

namespace TimeScaleController
{
    public class TimeScalePopup : PopupWindowContent
    {
        const string ProjectScaleTip =
            "Outside Play Mode this number is the Time Scale in Project Settings > Time.\n" +
            "The game starts Play Mode with this value.\n" +
            "If it is not 1, set it to 1 there.";

        static readonly GUIContent EditModeNote = new GUIContent("Available only in Play Mode", ProjectScaleTip);
        static readonly GUIContent ProjectScaleWarning = new GUIContent("Project Time Scale is not 1", ProjectScaleTip);
        
        const float SliderMax = 10f;
        static readonly float[] Presets = { 0f, 0.25f, 0.5f, 1f, 2f, 5f };

        static readonly GUIContent StartToggleContent = new GUIContent(
            "Start Time Scale",
            "When Play starts, the game begins with this time scale.\n" +
            "Your own code can still change Time.timeScale after that.\n" +
            "0 means the game starts paused (use Resume to continue).");

        const float WindowWidth = 280f;
        const float Padding = 10f;
        const float Gap = 6f;
        const float SectionGap = 8f;
        const float BigValueHeight = 30f;
        const float StateHeight = 16f;
        const float SliderHeight = 18f;
        const float FieldHeight = 20f;
        const float ButtonHeight = 24f;
        const float FieldLabelWidth = 45f;
        const float StartLabelWidth = 130f;

        const float WindowHeight =
            Padding + BigValueHeight + StateHeight + SectionGap +
            SliderHeight + Gap + FieldHeight + SectionGap +
            ButtonHeight + Gap + ButtonHeight + SectionGap +
            FieldHeight + Padding;

        GUIStyle _bigValueStyle;
        GUIStyle _stateStyle;

        public override Vector2 GetWindowSize() => new Vector2(WindowWidth, WindowHeight);

        public override void OnOpen()
        {
            _bigValueStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 22,
                alignment = TextAnchor.MiddleCenter
            };

            // The note under the big value. Bold and a little bigger than the old
            // "mini grey" label, so it can be read without trying.
            _stateStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 11,
                alignment = TextAnchor.MiddleCenter,
                clipping = TextClipping.Clip
            };

            EditorApplication.update += RepaintWindow;
        }

        public override void OnClose() => EditorApplication.update -= RepaintWindow;

        void RepaintWindow()
        {
            if (editorWindow != null)
                editorWindow.Repaint();
        }

        public override void OnGUI(Rect rect)
        {
            float current = TimeScaleService.Current;
            float x = Padding;
            float y = Padding;
            float width = rect.width - Padding * 2f;

            DrawHeader(new Rect(x, y, width, BigValueHeight),
                       new Rect(x, y + BigValueHeight, width, StateHeight),
                       current);
            y += BigValueHeight + StateHeight + SectionGap;

            using (new EditorGUI.DisabledScope(!Application.isPlaying))
            {
                DrawSlider(new Rect(x, y, width, SliderHeight), current);
                y += SliderHeight + Gap;

                DrawValueField(new Rect(x, y, width, FieldHeight), current);
                y += FieldHeight + SectionGap;

                DrawPresets(new Rect(x, y, width, ButtonHeight), current);
                y += ButtonHeight + Gap;

                DrawActions(new Rect(x, y, width, ButtonHeight));
                y += ButtonHeight + SectionGap;
            }

            // Outside the scope above on purpose: it is a setting for the NEXT Play,
            // so it must also work in Edit Mode.
            DrawStartScale(new Rect(x, y, width, FieldHeight));
        }

        // The color is set directly on the text style.
        // GUI.contentColor is not used here anymore: it multiplies the color of the
        // style's own text (grey), so the result was always a dark and faded color.
        void DrawHeader(Rect valueRect, Rect stateRect, float current)
        {
            bool playing = Application.isPlaying;
            bool projectScaleIsNotOne = !playing && !Mathf.Approximately(current, 1f);

            Color color;

            if (playing) color = GetStateColor();
            else if (projectScaleIsNotOne) color = GetWarningColor();
            else color = GetInactiveColor();

            _bigValueStyle.normal.textColor = color;
            _stateStyle.normal.textColor = color;

            GUI.Label(valueRect, $"{current:0.##}x", _bigValueStyle);

            if (playing)
                GUI.Label(stateRect, TimeScaleService.GetStateLabel(), _stateStyle);
            else
                GUI.Label(stateRect, projectScaleIsNotOne ? ProjectScaleWarning : EditModeNote, _stateStyle);
        }
        // [x] Start Time Scale   [ 1 ]
        static void DrawStartScale(Rect rect)
        {
            var toggleRect = new Rect(rect.x, rect.y, StartLabelWidth, rect.height);
            var fieldRect = new Rect(rect.x + StartLabelWidth, rect.y, rect.width - StartLabelWidth, rect.height);

            bool enabled = StartTimeScaleSettings.Enabled;

            EditorGUI.BeginChangeCheck();
            bool newEnabled = EditorGUI.ToggleLeft(toggleRect, StartToggleContent, enabled);
            if (EditorGUI.EndChangeCheck())
                StartTimeScaleSettings.Enabled = newEnabled;

            using (new EditorGUI.DisabledScope(!enabled))
            {
                EditorGUI.BeginChangeCheck();
                float typedValue = EditorGUI.DelayedFloatField(fieldRect, StartTimeScaleSettings.Value);
                if (EditorGUI.EndChangeCheck())
                    StartTimeScaleSettings.Value = typedValue;
            }
        }

        static void DrawSlider(Rect rect, float current)
        {
            EditorGUI.BeginChangeCheck();
            float sliderValue = GUI.HorizontalSlider(rect, current, 0f, SliderMax);
            if (EditorGUI.EndChangeCheck())
                TimeScaleService.Set(sliderValue);
        }

        static void DrawValueField(Rect rect, float current)
        {
            var labelRect = new Rect(rect.x, rect.y, FieldLabelWidth, rect.height);
            var fieldRect = new Rect(rect.x + FieldLabelWidth, rect.y, rect.width - FieldLabelWidth, rect.height);

            EditorGUI.LabelField(labelRect, "Value");

            EditorGUI.BeginChangeCheck();
            float typedValue = EditorGUI.DelayedFloatField(fieldRect, current);
            if (EditorGUI.EndChangeCheck())
                TimeScaleService.Set(typedValue);
        }

        static void DrawPresets(Rect rect, float current)
        {
            float spacing = 4f;
            float buttonWidth = (rect.width - spacing * (Presets.Length - 1)) / Presets.Length;

            for (int i = 0; i < Presets.Length; i++)
            {
                var buttonRect = new Rect(rect.x + i * (buttonWidth + spacing), rect.y, buttonWidth, rect.height);
                var oldColor = GUI.backgroundColor;

                if (Mathf.Approximately(current, Presets[i]))
                    GUI.backgroundColor = new Color(0.4f, 0.7f, 1f);

                if (GUI.Button(buttonRect, Presets[i].ToString("0.##")))
                    TimeScaleService.Set(Presets[i]);

                GUI.backgroundColor = oldColor;
            }
        }

        static void DrawActions(Rect rect)
        {
            float spacing = 4f;
            float buttonWidth = (rect.width - spacing) / 2f;

            var pauseRect = new Rect(rect.x, rect.y, buttonWidth, rect.height);
            var resetRect = new Rect(rect.x + buttonWidth + spacing, rect.y, buttonWidth, rect.height);

            string pauseLabel = TimeScaleService.IsPaused ? "Resume" : "Pause";

            if (GUI.Button(pauseRect, pauseLabel))
            {
                if (TimeScaleService.IsPaused) TimeScaleService.Resume();
                else TimeScaleService.Pause();
            }

            if (GUI.Button(resetRect, "Reset to 1"))
                TimeScaleService.ResetToNormal();
        }

        static Color GetStateColor()
        {
            Color color;

            switch (TimeScaleService.GetState())
            {
                case TimeScaleState.Paused: color = new Color(0.95f, 0.4f, 0.4f); break;
                case TimeScaleState.SlowMotion: color = new Color(0.4f, 0.7f, 1f); break;
                case TimeScaleState.FastForward: color = new Color(1f, 0.7f, 0.3f); break;
                default: color = new Color(0.35f, 0.8f, 0.4f); break;
            }

            // These colors are made for a dark background. On the light theme
            // they are too pale, so they are made darker there.
            return EditorGUIUtility.isProSkin ? color : Color.Lerp(color, Color.black, 0.45f);
        }

        // Used outside Play Mode. Clearly readable, only a bit calmer than the Play Mode colors.
        static Color GetInactiveColor()
        {
            return EditorGUIUtility.isProSkin
                ? new Color(0.72f, 0.72f, 0.72f)
                : new Color(0.25f, 0.25f, 0.25f);
        }
        
        // Orange, same idea as Fast Forward. Darker on the light theme, like the other colors.
        static Color GetWarningColor()
        {
            Color color = new Color(1f, 0.7f, 0.3f);
            return EditorGUIUtility.isProSkin ? color : Color.Lerp(color, Color.black, 0.45f);
        }
    }
}