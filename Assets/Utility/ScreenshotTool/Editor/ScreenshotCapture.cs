using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ScreenshotTool
{
    public static class ScreenshotCapture
    {
        const string FolderName = "Screenshots";
        const string UiLayerName = "UI";
        const int MinSize = 16;
        const int MaxSize = 8192;
        const int AntiAliasing = 4;

        public static string FolderPath => Path.Combine(Application.dataPath, FolderName);

        // ---------- Public ----------

        public static void TakeScreenshot()
        {
            List<Camera> cameras = GetGameCameras();

            if (cameras.Count == 0)
            {
                Debug.LogWarning("Screenshot: no active Camera found in the scene.");
                return;
            }

            Vector2Int size = GetTargetSize();
            Texture2D texture = RenderCameras(cameras, size);

            Save(texture, size);
            Object.DestroyImmediate(texture);
        }

        public static Vector2Int GetTargetSize()
        {
            Vector2Int viewSize = GetViewSize();

            switch (ScreenshotSettings.Preset)
            {
                case ResolutionPreset.ViewSize: return ClampSize(viewSize);
                case ResolutionPreset.ViewSizeX2: return ClampSize(viewSize * 2);
                case ResolutionPreset.ViewSizeX4: return ClampSize(viewSize * 4);
                case ResolutionPreset.HD1080: return new Vector2Int(1920, 1080);
                case ResolutionPreset.QHD1440: return new Vector2Int(2560, 1440);
                case ResolutionPreset.UHD4K: return new Vector2Int(3840, 2160);
                default:
                    return ClampSize(new Vector2Int(ScreenshotSettings.CustomWidth, ScreenshotSettings.CustomHeight));
            }
        }

        // First screenshot: "Name.png" (no number).
        // If that file already exists, we add a number so nothing is overwritten.
        public static string GetNextFileName()
        {
            string baseName = GetBaseName();
            string fileName = baseName + ".png";
            int number = 1;

            while (File.Exists(Path.Combine(FolderPath, fileName)))
            {
                fileName = $"{baseName}_{number:0000}.png";
                number++;
            }

            return fileName;
        }

        // ---------- Cameras ----------

        static List<Camera> GetGameCameras()
        {
            var cameras = new List<Camera>();

            foreach (Camera camera in Camera.allCameras)
            {
                if (camera.cameraType != CameraType.Game || camera.targetTexture != null)
                    continue;

                // URP: an Overlay camera is rendered by its Base camera (camera stack).
                // Rendering it on its own is wrong, so we skip it here.
                if (IsOverlayCamera(camera))
                    continue;

                cameras.Add(camera);
            }

            // Lower depth is drawn first, exactly like the Game View does.
            cameras.Sort((a, b) => a.depth.CompareTo(b.depth));
            return cameras;
        }

        // TryGetComponent on purpose: GetUniversalAdditionalCameraData() would ADD a component to the camera.
        static bool IsOverlayCamera(Camera camera)
        {
            return camera.TryGetComponent(out UniversalAdditionalCameraData data)
                   && data.renderType == CameraRenderType.Overlay;
        }

        // The Base camera itself + every Overlay camera in its stack.
        static IEnumerable<Camera> GetCameraWithStack(Camera baseCamera)
        {
            yield return baseCamera;

            if (!baseCamera.TryGetComponent(out UniversalAdditionalCameraData data)
                || data.renderType != CameraRenderType.Base
                || data.cameraStack == null)
                yield break;

            foreach (Camera overlay in data.cameraStack)
            {
                if (overlay != null)
                    yield return overlay;
            }
        }

        // ---------- Rendering ----------

        static Texture2D RenderCameras(List<Camera> cameras, Vector2Int size)
        {
            bool usesSrp = GraphicsSettings.currentRenderPipeline != null;

            // URP post-processing (Bloom, Tonemapping, ...) needs a high dynamic range target.
            // An 8-bit ARGB32 render texture makes Camera.Render() skip or break these effects,
            // so under URP we render into a half-float (HDR) texture and convert to 8-bit afterwards.
            // MSAA also comes from the URP Asset, so the render texture itself does not need it.
            RenderTextureFormat format = usesSrp ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32;
            int msaa = usesSrp ? 1 : AntiAliasing;

            RenderTexture renderTexture = RenderTexture.GetTemporary(
                size.x, size.y, 24, format, RenderTextureReadWrite.Default, msaa);
            RenderTexture ldrTexture = null;
            RenderTexture previousActive = RenderTexture.active;

            try
            {
                RenderToTexture(cameras, renderTexture);

                // HDR -> normal 8-bit image (this is what a PNG needs).
                RenderTexture readTexture = renderTexture;

                if (usesSrp)
                {
                    ldrTexture = RenderTexture.GetTemporary(
                        size.x, size.y, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, 1);
                    Graphics.Blit(renderTexture, ldrTexture);
                    readTexture = ldrTexture;
                }

                RenderTexture.active = readTexture;

                var texture = new Texture2D(size.x, size.y, TextureFormat.RGB24, false);
                texture.ReadPixels(new Rect(0, 0, size.x, size.y), 0, 0);
                return texture;
            }
            finally
            {
                RenderTexture.active = previousActive;
                RenderTexture.ReleaseTemporary(renderTexture);

                if (ldrTexture != null)
                    RenderTexture.ReleaseTemporary(ldrTexture);
            }
        }

        static void RenderToTexture(List<Camera> cameras, RenderTexture target)
        {
            bool includeUi = ScreenshotSettings.IncludeUI;
            bool includePostProcessing = ScreenshotSettings.IncludePostProcessing;

            // The last camera is drawn on top, so the UI goes there.
            Camera uiCamera = cameras[cameras.Count - 1];

            // Every change we make in the scene adds its "undo" here.
            // They all run at the end, even if something throws, so the scene is never left changed.
            var undo = new List<System.Action>();

            try
            {
                foreach (Camera camera in cameras)
                {
                    camera.targetTexture = target;
                    undo.Add(() => camera.targetTexture = null);

                    if (!includeUi)
                        HideUiLayer(camera, undo);
                    else if (camera == uiCamera)
                        MoveOverlayCanvasesToCamera(camera, undo);

                    if (includePostProcessing)
                        PrepareCamera(camera);
                    else
                        DisablePostProcessing(camera, undo);

                    camera.Render();
                }
            }
            finally
            {
                for (int i = undo.Count - 1; i >= 0; i--)
                    undo[i]();
            }
        }

        // ---------- Post-processing ----------

        // URP only. Small safety steps before a manual render.
        static void PrepareCamera(Camera camera)
        {
            if (!camera.TryGetComponent(out UniversalAdditionalCameraData data))
                return;

            if (!data.renderPostProcessing)
            {
                Debug.LogWarning(
                    $"Screenshot: 'Post Processing' is ticked in Screenshot Settings, but it is OFF on camera '{camera.name}'. " +
                    "Turn it on in the camera's Rendering section.",
                    camera);
            }

            // Only does something when Volume Update Mode is "Via Scripting" (on the camera or in the URP Asset).
            // In the normal "Every Frame" mode it does nothing.
            camera.UpdateVolumeStack();
        }

        // Turns post-processing off for this one render (Base camera + its Overlay cameras).
        static void DisablePostProcessing(Camera camera, List<System.Action> undo)
        {
            foreach (Camera stackCamera in GetCameraWithStack(camera))
            {
                if (!stackCamera.TryGetComponent(out UniversalAdditionalCameraData data) || !data.renderPostProcessing)
                    continue;

                data.renderPostProcessing = false;
                undo.Add(() => data.renderPostProcessing = true);
            }
        }

        // ---------- UI ----------

        // "Include UI" is off: hide the UI layer, so Camera-space and World-space canvases disappear too.
        // (Overlay canvases are never drawn by a camera, so they are already out.)
        static void HideUiLayer(Camera camera, List<System.Action> undo)
        {
            int uiLayer = LayerMask.NameToLayer(UiLayerName);

            if (uiLayer < 0)
                return;

            foreach (Camera stackCamera in GetCameraWithStack(camera))
            {
                int oldMask = stackCamera.cullingMask;
                stackCamera.cullingMask &= ~(1 << uiLayer);
                undo.Add(() => stackCamera.cullingMask = oldMask);
            }
        }

        // Screen Space - Overlay UI is not drawn by any camera, so Camera.Render() never sees it.
        // For this one render we switch those canvases to Screen Space - Camera, then switch them back.
        static void MoveOverlayCanvasesToCamera(Camera camera, List<System.Action> undo)
        {
            int topLayerId = SortingLayer.layers[SortingLayer.layers.Length - 1].id;
            int oldMask = camera.cullingMask;
            bool changed = false;

            undo.Add(() => camera.cullingMask = oldMask);

            foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                    continue;

                Camera oldWorldCamera = canvas.worldCamera;
                float oldPlaneDistance = canvas.planeDistance;
                int oldSortingLayerId = canvas.sortingLayerID;
                int oldSortingOrder = canvas.sortingOrder;

                undo.Add(() =>
                {
                    if (canvas == null)
                        return;

                    canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    canvas.worldCamera = oldWorldCamera;
                    canvas.planeDistance = oldPlaneDistance;
                    canvas.sortingLayerID = oldSortingLayerId;
                    canvas.sortingOrder = oldSortingOrder;
                });

                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = camera.nearClipPlane + 0.1f;

                // Overlay UI is always on top. In Camera mode it is sorted with sprites,
                // so we push it to the top sorting layer to keep it in front.
                canvas.sortingLayerID = topLayerId;
                canvas.sortingOrder = Mathf.Clamp(canvas.sortingOrder + 20000, short.MinValue, short.MaxValue);

                // In Camera mode the camera must "see" the canvas layer, or the canvas is not drawn.
                camera.cullingMask |= 1 << canvas.gameObject.layer;

                changed = true;
            }

            if (changed)
                Canvas.ForceUpdateCanvases();
        }

        // ---------- Saving ----------

        static void Save(Texture2D texture, Vector2Int size)
        {
            Directory.CreateDirectory(FolderPath);

            string fileName = GetNextFileName();
            File.WriteAllBytes(Path.Combine(FolderPath, fileName), texture.EncodeToPNG());

            string assetPath = "Assets/" + FolderName + "/" + fileName;
            AssetDatabase.ImportAsset(assetPath);

            // Passing the asset as context: clicking the Console message highlights the file.
            var asset = AssetDatabase.LoadAssetAtPath<Object>(assetPath);
            Debug.Log($"Screenshot saved: {assetPath} ({size.x} x {size.y})", asset);
        }

        // ---------- Helpers ----------

        static Vector2Int GetViewSize()
        {
            Vector2 gameSize = Handles.GetMainGameViewSize();
            var size = new Vector2Int(Mathf.RoundToInt(gameSize.x), Mathf.RoundToInt(gameSize.y));

            if (size.x <= 0 || size.y <= 0)
                return new Vector2Int(1920, 1080);

            return size;
        }

        static Vector2Int ClampSize(Vector2Int size)
        {
            return new Vector2Int(
                Mathf.Clamp(size.x, MinSize, MaxSize),
                Mathf.Clamp(size.y, MinSize, MaxSize));
        }

        // Custom name first. If it is empty, we use the project name.
        static string GetBaseName()
        {
            string name = MakeSafe(ScreenshotSettings.CustomName);

            if (name.Length == 0)
                name = MakeSafe(PlayerSettings.productName);

            return name.Length == 0 ? "Screenshot" : name;
        }

        // Removes characters that Windows and macOS do not allow in file names.
        static string MakeSafe(string text)
        {
            text = text.Trim();

            foreach (char invalidChar in Path.GetInvalidFileNameChars())
                text = text.Replace(invalidChar, '_');

            return text.Replace(' ', '_');
        }
    }
}