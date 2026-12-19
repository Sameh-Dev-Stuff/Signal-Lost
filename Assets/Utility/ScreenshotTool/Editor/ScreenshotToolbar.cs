using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Toolbars;
using UnityEngine;

namespace ScreenshotTool
{
    public static class ScreenshotToolbar
    {
        // Same path as the old "Screenshot Button", so it stays where you docked it.
        const string ElementPath = "Screenshot Button";

        // One toolbar element that returns two parts: the main button and a small settings button.
        // The main toolbar draws them together as one group.
        [MainToolbarElement(ElementPath, defaultDockPosition = MainToolbarDockPosition.Middle)]
        public static IEnumerable<MainToolbarElement> CreateElements()
        {
            var cameraIcon = EditorGUIUtility.IconContent("Camera Icon").image as Texture2D;
            var settingsIcon = EditorGUIUtility.IconContent("d_Settings").image as Texture2D;

            yield return new MainToolbarDropdown(
                new MainToolbarContent("", settingsIcon, "Screenshot settings"),
                ShowPopup);

            yield return new MainToolbarButton(
                new MainToolbarContent("Screenshot", cameraIcon, "Take a screenshot with the current settings"),
                ScreenshotCapture.TakeScreenshot);
        }

        static void ShowPopup(Rect buttonRect)
        {
            PopupWindow.Show(buttonRect, new ScreenshotPopup());
        }
    }
}