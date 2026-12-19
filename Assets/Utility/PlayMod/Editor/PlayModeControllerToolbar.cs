using UnityEditor;
using UnityEditor.Toolbars;
using UnityEngine;

namespace PlayModeController
{
    public static class PlayModeControllerToolbar
    {
        // Keep this id as it is. Unity remembers the button's position in the toolbar by it.
        const string ElementPath = "Play Mode Controller";

        const string Label = "Play Mode Options";
        const string Tooltip = "Enter Play Mode Options";

        // The label never changes, so nothing has to watch the settings
        // and refresh the toolbar anymore.
        [MainToolbarElement(ElementPath, defaultDockPosition = MainToolbarDockPosition.Middle)]
        public static MainToolbarElement CreateElement()
        {
            var icon = EditorGUIUtility.IconContent("d_Settings").image as Texture2D;
            var content = new MainToolbarContent(Label, icon, Tooltip);

            return new MainToolbarDropdown(content, ShowPopup);
        }

        static void ShowPopup(Rect buttonRect)
        {
            PopupWindow.Show(buttonRect, new PlayModeControllerPopup());
        }
    }
}