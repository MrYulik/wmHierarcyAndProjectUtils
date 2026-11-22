using System;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Whitemount.WMAutoSave.Editor.Storage
{
    internal sealed class SceneSnapshotStore : ISceneSnapshotStorage
    {
        internal const string SnapshotRoot = "Assets/wmAutoSave/Recovery";

        public bool TryCreateSnapshot(
            Scene scene,
            int retentionCount,
            out string snapshotPath,
            out string error)
        {
            snapshotPath = string.Empty;
            error = string.Empty;

            if (!scene.IsValid() || !scene.isLoaded)
            {
                error = "The scene is not loaded.";
                return false;
            }

            try
            {
                string sceneFolder = SnapshotRoot + "/" + GetSceneKey(scene);
                EnsureAssetFolder(sceneFolder);

                string timestamp = DateTime.UtcNow.ToString(
                    "yyyyMMdd_HHmmss_fff", CultureInfo.InvariantCulture);
                string name = SanitizeFileName(scene.name);
                string suffix = Guid.NewGuid().ToString("N").Substring(0, 8);
                string path = sceneFolder + "/" + timestamp + "_" + name + "_" + suffix + ".unity";

                if (!EditorSceneManager.SaveScene(scene, path, saveAsCopy: true))
                {
                    error = "Unity could not save the scene copy at " + path;
                    return false;
                }

                snapshotPath = path;
                try
                {
                    RemoveOldSnapshots(sceneFolder, retentionCount);
                }
                catch (Exception cleanupException)
                {
                    Debug.LogWarning("[wmAutoSave] Copy was saved, but old copies could not be " +
                        "removed: " + cleanupException.Message);
                }
                return true;
            }
            catch (Exception exception)
            {
                error = exception.ToString();
                return false;
            }
        }

        private static string GetSceneKey(Scene scene)
        {
            if (!string.IsNullOrEmpty(scene.path))
            {
                string guid = AssetDatabase.AssetPathToGUID(scene.path);
                if (!string.IsNullOrEmpty(guid)) return guid;
            }

            return "unsaved_" + SanitizeFileName(scene.name) + "_" + scene.handle;
        }

        internal static void EnsureAssetFolder(string assetFolder)
        {
            string current = "Assets";
            string[] parts = assetFolder.Split('/');

            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    string guid = AssetDatabase.CreateFolder(current, parts[i]);
                    if (string.IsNullOrEmpty(guid))
                        throw new IOException("Could not create Unity asset folder: " + next);
                }
                current = next;
            }
        }

        private static void RemoveOldSnapshots(string assetFolder, int retentionCount)
        {
            string absoluteFolder = ToAbsoluteProjectPath(assetFolder);
            string[] files = Directory.GetFiles(absoluteFolder, "*.unity", SearchOption.TopDirectoryOnly)
                .OrderByDescending(File.GetLastWriteTimeUtc)
                .ToArray();

            for (int i = Mathf.Max(1, retentionCount); i < files.Length; i++)
            {
                string assetPath = assetFolder + "/" + Path.GetFileName(files[i]);
                if (!AssetDatabase.DeleteAsset(assetPath))
                    Debug.LogWarning("[wmAutoSave] Could not remove old copy: " + assetPath);
            }
        }

        internal static string ToAbsoluteProjectPath(string assetPath)
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            return Path.GetFullPath(Path.Combine(projectRoot, assetPath.Replace('/', Path.DirectorySeparatorChar)));
        }

        private static string SanitizeFileName(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "Untitled";
            foreach (char character in Path.GetInvalidFileNameChars())
                value = value.Replace(character, '_');
            return value.Replace('/', '_').Replace('\\', '_');
        }
    }
}
