using System;
using System.Collections.Generic;
using UnityEditor;

namespace SceneSwitcher
{
    public static class SavedSceneStore
    {
        static readonly string PrefsKey = "SceneSwitcher.SavedScenes." + PlayerSettings.productGUID;

        // The list keeps the order the user added scenes in.
        // The set is only for fast "is it already saved?" checks.
        static List<string> guids;
        static HashSet<string> guidSet;

        // Scenes that were deleted or moved out of the project are skipped here,
        // but their GUID stays saved, so they come back if the file comes back.
        public static List<string> GetPaths()
        {
            EnsureLoaded();

            var paths = new List<string>(guids.Count);

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);

                if (!string.IsNullOrEmpty(path))
                    paths.Add(path);
            }

            return paths;
        }

        public static void Add(string path) => AddMany(new[] { path });

        public static void AddMany(IEnumerable<string> paths)
        {
            EnsureLoaded();

            bool changed = false;

            foreach (string path in paths)
            {
                string guid = AssetDatabase.AssetPathToGUID(path);

                if (string.IsNullOrEmpty(guid) || !guidSet.Add(guid))
                    continue;

                guids.Add(guid);
                changed = true;
            }

            if (changed)
                Save();
        }

        public static void Remove(string path)
        {
            EnsureLoaded();

            string guid = AssetDatabase.AssetPathToGUID(path);

            if (!guidSet.Remove(guid))
                return;

            guids.Remove(guid);
            Save();
        }

        public static void Clear()
        {
            EnsureLoaded();

            guids.Clear();
            guidSet.Clear();
            Save();
        }

        static void EnsureLoaded()
        {
            if (guids != null)
                return;

            guids = new List<string>();
            guidSet = new HashSet<string>();

            string text = EditorPrefs.GetString(PrefsKey, "");

            // The set also removes duplicates if the saved text ever contains any.
            foreach (string guid in text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (guidSet.Add(guid))
                    guids.Add(guid);
            }
        }

        static void Save()
        {
            EditorPrefs.SetString(PrefsKey, string.Join(",", guids));
        }
    }
}