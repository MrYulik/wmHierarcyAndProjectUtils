using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Whitemount.WMAutoSave.Editor.Recovery;

namespace Whitemount.WMAutoSave.Editor.Settings
{
    internal static class AutoSaveSettingsProvider
    {
        [SettingsProvider]
        private static SettingsProvider CreateProvider()
        {
            return new SettingsProvider("Project/wmAutoSave", SettingsScope.Project)
            {
                label = "wmAutoSave",
                guiHandler = DrawSettings,
                keywords = new HashSet<string>
                {
                    "wmAutoSave", "auto save", "checkpoint", "recovery", "watchdog"
                }
            };
        }

        private static void DrawSettings(string searchContext)
        {
            AutoSaveSettings settings = AutoSaveSettings.instance;

            EditorGUILayout.LabelField("Automatic saving", EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();

            bool enabled = EditorGUILayout.Toggle("Enabled", settings.IsEnabled);
            int interval = EditorGUILayout.IntSlider("Interval (seconds)", settings.IntervalSeconds, 10, 3600);
            int retention = EditorGUILayout.IntSlider("Copies per scene", settings.MaxSnapshotsPerScene, 1, 100);
            bool saveScenes = EditorGUILayout.Toggle("Save original scenes", settings.SaveOriginalScenes);
            bool saveAssets = EditorGUILayout.Toggle("Save modified assets", settings.SaveAssets);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Crash recovery", EditorStyles.boldLabel);
            bool openRecovery = EditorGUILayout.Toggle("Open recovery after crash", settings.OpenRecoveryAfterCrash);
            bool useWatchdog = EditorGUILayout.Toggle("Use native watchdog (Windows)", settings.UseNativeWatchdog);

            EditorGUILayout.HelpBox("The native watchdog setting takes effect after restarting Unity. " +
                "Crash recovery also works through the session marker when the watchdog is off.",
                MessageType.None);

            if (EditorGUI.EndChangeCheck())
            {
                settings.Configure(enabled, interval, retention, saveScenes, saveAssets,
                    openRecovery, useWatchdog);
            }

            EditorGUILayout.HelpBox(
                "wmAutoSave copies modified scenes before saving originals. Copies are kept in " +
                "Assets/wmAutoSave/Recovery. Unsaved new scenes are copied but need a name " +
                "before their original can be saved.", MessageType.Info);

            EditorGUILayout.Space();
            if (GUILayout.Button("Save Now")) AutoSaveBootstrap.SaveNow();
            if (GUILayout.Button("Open Recovery")) SceneRecoveryWindow.Open();
        }
    }
}
