using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Whitemount.WMAutoSave.Editor.Storage;

namespace Whitemount.WMAutoSave.Editor.Recovery
{
    internal sealed class SceneRecoveryWindow : EditorWindow
    {
        private sealed class SnapshotEntry
        {
            internal string path;
            internal string originalPath;
            internal DateTime createdUtc;
        }

        private readonly List<SnapshotEntry> _entries = new List<SnapshotEntry>();
        private Vector2 _scroll;

        [MenuItem("Tools/wmAutoSave/Recovery")]
        internal static void Open()
        {
            SceneRecoveryWindow window = GetWindow<SceneRecoveryWindow>("wmAutoSave Recovery");
            window.minSize = new Vector2(650, 320);
            window.Refresh();
            window.Show();
        }

        private void OnEnable()
        {
            Refresh();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Scene recovery", EditorStyles.boldLabel);
            if (CrashSessionTracker.IsRecoveryPending)
                EditorGUILayout.HelpBox("The previous Unity session ended without a normal quit. " +
                    "Choose a saved copy below.", MessageType.Warning);
            else
                EditorGUILayout.HelpBox("You can open or restore any retained scene copy. " +
                    "After opening a copy, use Save As before editing it.", MessageType.Info);

            if (_entries.Count == 0)
                EditorGUILayout.HelpBox("No scene copies were found.", MessageType.Info);

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            foreach (SnapshotEntry entry in _entries)
            {
                EditorGUILayout.BeginVertical("box");
                EditorGUILayout.LabelField(Path.GetFileNameWithoutExtension(entry.path), EditorStyles.boldLabel);
                EditorGUILayout.LabelField("Saved", entry.createdUtc.ToLocalTime().ToString("g"));
                EditorGUILayout.LabelField("Original", string.IsNullOrEmpty(entry.originalPath)
                    ? "Unknown or never saved" : entry.originalPath);

                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("Open copy")) OpenCopy(entry);
                using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(entry.originalPath)))
                {
                    if (GUILayout.Button("Restore original")) RestoreOriginal(entry);
                }
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
            }
            EditorGUILayout.EndScrollView();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Refresh")) Refresh();
            GUILayout.FlexibleSpace();
            if (CrashSessionTracker.IsRecoveryPending && GUILayout.Button("Dismiss"))
            {
                CrashSessionTracker.MarkRecoveryHandled();
                Close();
            }
            EditorGUILayout.EndHorizontal();
        }

        private void Refresh()
        {
            _entries.Clear();
            AddFromRoot(SceneSnapshotStore.SnapshotRoot);
            // Read copies made by the first version of wmAutoSave as well.
            AddFromRoot("Assets/Recovery");
            _entries.Sort((a, b) => b.createdUtc.CompareTo(a.createdUtc));
        }

        private void AddFromRoot(string root)
        {
            string absoluteRoot = SceneSnapshotStore.ToAbsoluteProjectPath(root);
            if (!Directory.Exists(absoluteRoot)) return;

            try
            {
                foreach (string file in Directory.GetFiles(absoluteRoot, "*.unity", SearchOption.AllDirectories))
                {
                    string relative = file.Substring(
                        Directory.GetParent(Application.dataPath).FullName.Length)
                        .TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                        .Replace('\\', '/');

                    string folderName = Path.GetFileName(Path.GetDirectoryName(file));
                    string originalPath = AssetDatabase.GUIDToAssetPath(folderName);
                    if (!originalPath.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase) ||
                        !originalPath.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
                        originalPath = string.Empty;

                    _entries.Add(new SnapshotEntry
                    {
                        path = relative,
                        originalPath = originalPath,
                        createdUtc = File.GetLastWriteTimeUtc(file)
                    });
                }
            }
            catch (Exception exception)
            {
                Debug.LogError("[wmAutoSave] Could not list scene copies: " + exception);
            }
        }

        private void OpenCopy(SnapshotEntry entry)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            try
            {
                EditorSceneManager.OpenScene(entry.path, OpenSceneMode.Single);
                CrashSessionTracker.MarkRecoveryHandled();
                Close();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        private void RestoreOriginal(SnapshotEntry entry)
        {
            if (string.IsNullOrEmpty(entry.originalPath)) return;
            if (!EditorUtility.DisplayDialog("Restore scene",
                    "Replace " + entry.originalPath + " with this copy? " +
                    "wmAutoSave will keep a copy of the current original first.",
                    "Restore", "Cancel")) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            try
            {
                string folder = Path.GetDirectoryName(entry.path).Replace('\\', '/');
                string safetyPath = folder + "/" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff") +
                    "_before_restore.unity";
                if (!AssetDatabase.CopyAsset(entry.originalPath, safetyPath))
                    throw new IOException("Could not make a safety copy of " + entry.originalPath);

                Scene recovered = EditorSceneManager.OpenScene(entry.path, OpenSceneMode.Single);
                if (!EditorSceneManager.SaveScene(recovered, entry.originalPath))
                    throw new IOException("Unity could not restore " + entry.originalPath);

                CrashSessionTracker.MarkRecoveryHandled();
                Debug.Log("[wmAutoSave] Restored " + entry.originalPath +
                    ". Previous version: " + safetyPath);
                Close();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorUtility.DisplayDialog("Restore failed", exception.Message, "OK");
            }
        }
    }
}
